import React, { useState, useEffect, useContext } from 'react';
import firebase from 'firebase/app';
import 'firebase/firestore';
import {
  TextField, Button, MenuItem, Grid, Typography, makeStyles, Container,
  FormGroup, FormControlLabel, Checkbox, Box, Chip, Paper
} from '@material-ui/core';
import { DatePicker } from '@material-ui/pickers';
import { Portlet, PortletContent } from 'components';
import styles from './styles';
import { AuthContext } from 'services/auth';
import AdminTopicSelectDialog from 'components/AdminTopicSelectDialog';
import CurrentGroupSessionsTable from './CurrentGroupSessionsTable';
import { useSnackbar } from 'notistack';
import moment from 'moment-timezone';

const useStyles = makeStyles(styles);

const GroupSessions = () => {
  const auth = useContext(AuthContext);
  const { enqueueSnackbar } = useSnackbar();
  const [isUpdateDialogOpen, setUpdateDialogOpen] = useState(false);
  const classes = useStyles();
  const [loading, setLoading] = useState(false);
  const [tutors, setTutors] = useState([]);
  const [selectedTutorId, setSelectedTutorId] = useState('');
  // Removed currentDatePicker state as it's not needed
  const [selectedDates, setSelectedDates] = useState([]);
  const [time, setTime] = useState('');
  const [numberOfLessons, setNumberOfLessons] = useState('');
  const [selectedLessons, setSelectedLessons] = useState([]);
  const [repeatGroupSession, setRepeatGroupSession] = useState(false);
  const [numberOfRepetitions, setNumberOfRepetitions] = useState(1);

  const onSubmitTopicHandler = (topicData) => {
    setSelectedLessons(topicData.topics);
    setUpdateDialogOpen(false);
  };

  useEffect(() => {
    const fetchTutors = async () => {
      try {
        const result = await auth.api.admin.getAllTutors();
        setTutors(result.tutors);
      } catch (error) {
        console.error('Error fetching tutors:', error);
      }
    };

    fetchTutors();
  }, [auth]);

  const handleDateSelection = (date) => {
    if (!date || !numberOfLessons) return;

    const lessonCount = parseInt(numberOfLessons);
    const newSelectedDates = [...selectedDates];
    const [hours, minutes] = time.split(':').map(Number);
    const initialWhen = date
      .set({ hour: hours, minute: minutes, second: 0, millisecond: 0 })
      .toMillis();
    const when = initialWhen + 0 * 7 * 24 * 60 * 60 * 1000;
    // Check if date is already selected
    const existingIndex = newSelectedDates.findIndex((selectedDate) =>
      moment(selectedDate).isSame(moment(when), 'day')
    );
    if (existingIndex >= 0) {
      enqueueSnackbar('Date already selected', { variant: 'info' });
    } else {
      // Add the date if not selected and we haven't reached the limit
      if (newSelectedDates.length < lessonCount) {
        newSelectedDates.push(when);
      } else {
        enqueueSnackbar(
          `You can only select ${lessonCount} dates for ${lessonCount} lessons`,
          {
            variant: 'warning'
          }
        );
        return;
      }
    }

    // Sort dates chronologically
    newSelectedDates.sort((a, b) => moment(a).valueOf() - moment(b).valueOf());
    setSelectedDates(newSelectedDates);

    // No need to update current date picker as the state is not used
  };

  // Reset selected dates when number of lessons changes
  useEffect(() => {
    if (numberOfLessons && selectedDates.length > parseInt(numberOfLessons)) {
      setSelectedDates(selectedDates.slice(0, parseInt(numberOfLessons)));
    } else if (numberOfLessons === '') {
      setSelectedDates([]);
    }
  }, [numberOfLessons]);

  const handleRemoveDate = (indexToRemove) => {
    const newDates = selectedDates.filter((_, i) => i !== indexToRemove);
    setSelectedDates(newDates);
  };
  const selectedTutor = tutors.find(
    (tutor) => tutor.tutorId === selectedTutorId
  );
  console.log({ selectedTutor });
  const addGroupSession = async () => {
    setLoading(true);
    const db = firebase.firestore();

    if (
      selectedDates.length === 0 ||
      selectedDates.length !== parseInt(numberOfLessons) ||
      !time ||
      selectedLessons.length === 0
    ) {
      console.error(
        'Selected dates must match number of lessons, time, and lessons must be selected and valid.'
      );
      setLoading(false);
      return;
    }

    try {
      const bookings = [];
      const [hours, minutes] = time.split(':').map(Number);

      // Use the first selected date as the initial date for the group session
      const initialWhen = selectedDates[0];

      const lessonCount = selectedLessons.length;

      // Find the selected tutor's information
      const selectedTutor = tutors.find(
        (tutor) => tutor.tutorId === selectedTutorId
      );
      console.log(selectedTutor?.profile?.isPte);

      selectedLessons.forEach((selectedLesson, i) => {
        const bookingId = db.collection('bookings').doc().id;
        // Use the corresponding selected date for each lesson
        const when = selectedDates[i];

        bookings.push({
          bookingId,
          when,
          tutor: {
            uid: selectedTutorId,
            name: selectedTutor?.profile.name,
            image: selectedTutor?.profile.image,
            status: selectedTutor?.profile.status,
            isPte: selectedTutor?.profile?.isPte ?? false
          },
          info: {
            topic: {
              course: selectedLesson.course,
              lesson: selectedLesson.lesson,
              material: selectedLesson.material
            }
          },
          payment: {
            amount: selectedTutor?.profile?.lessonRate ?? 65,
            paid: false
          },

          status: 'pending'
        });
      });

      const groupSessionData = {
        lessonCount,
        profile: {
          tutor: {
            name: selectedTutor?.profile.name,
            image: selectedTutor?.profile.image,
            status: selectedTutor?.profile.status,
            isPte: selectedTutor?.profile?.isPte ?? false
          }
        },
        status: 'pending',
        minStudentCount: 1,
        maxStudentCount: 49,
        repeat: repeatGroupSession,
        numberOfRepetitions: repeatGroupSession ? numberOfRepetitions : 0,
        tutor: selectedTutorId,
        when: initialWhen,
        bookings
      };
      console.log({ groupSessionData });
      await auth.api.admin.createGroupSession(groupSessionData);

      enqueueSnackbar('Group session added successfully!', {
        variant: 'success'
      });

      // Clear the states after successful addition
      setSelectedTutorId('');
      setSelectedDates([]);
      setTime('');
      setNumberOfLessons('');
      setSelectedLessons([]);
      setRepeatGroupSession(false);
      setNumberOfRepetitions(1);
    } catch (error) {
      console.error('Error adding group session:', error);
      const message = error.message || 'Failed to add group session';
      enqueueSnackbar(message, { variant: 'error' });
    } finally {
      setLoading(false);
    }
  };

  // Validation check for required fields
  const isFormValid =
    time &&
    selectedDates.length > 0 &&
    selectedDates.length === Number(numberOfLessons) &&
    selectedTutorId &&
    numberOfLessons &&
    selectedLessons.length === Number(numberOfLessons);

  const [timezoneAbbreviation, setTimezoneAbbreviation] = useState('');

  useEffect(() => {
    // Get the current timezone abbreviation using Moment.js
    const timezone = moment.tz(moment.tz.guess()).format('z');
    setTimezoneAbbreviation(timezone);
  }, []);
  const getHalfHourTimeOptions = () => {
    const options = [];
    for (let h = 0; h < 24; h++) {
      for (let m = 0; m < 60; m += 30) {
        const hour = h.toString().padStart(2, '0');
        const minute = m.toString().padStart(2, '0');
        options.push(`${hour}:${minute}`);
      }
    }
    return options;
  };

  return (
    <>
      {isUpdateDialogOpen && (
        <AdminTopicSelectDialog
          auth={auth}
          onSubmit={onSubmitTopicHandler}
          numberOfLessons={Number(numberOfLessons)}
          onClose={() => setUpdateDialogOpen(false)}
          isPte={
            tutors.find((tutor) => tutor.tutorId === selectedTutorId)?.profile
              ?.isPte ?? false
          }
        />
      )}

      <div className={classes.root}>
        <Typography variant="h2">Group Sessions</Typography>
      </div>

      <Container maxWidth="lg">
        <Typography variant="h4" className={classes.subtitle}>
          Current Group Sessions
        </Typography>
        <CurrentGroupSessionsTable auth={auth} />
      </Container>

      <Container maxWidth="lg">
        <Typography variant="h4" className={classes.subtitle}>
          Add a Group Session
        </Typography>
        <Portlet className={classes.portlet}>
          <PortletContent>
            <Grid
              container
              spacing={3}
              justifyContent="center"
              alignItems="flex-start">
              {/* Number of Lessons - First Position */}
              <Grid item xs={12} sm={6} md={3} lg={2}>
                <TextField
                  select
                  label="Number of Lessons"
                  variant="outlined"
                  className={classes.formField}
                  value={numberOfLessons}
                  onChange={(e) => {
                    setNumberOfLessons(e.target.value);
                    setSelectedDates([]);
                  }}>
                  <MenuItem value="5">5 Lessons</MenuItem>
                  <MenuItem value="10">10 Lessons</MenuItem>
                </TextField>
              </Grid>

              {/* Time */}
              <Grid item xs={12} sm={6} md={3} lg={2}>
                <TextField
                  select
                  label={`Time ${timezoneAbbreviation}`}
                  variant="outlined"
                  className={classes.formField}
                  value={time}
                  onChange={(e) => setTime(e.target.value)}>
                  {getHalfHourTimeOptions().map((t) => (
                    <MenuItem key={t} value={t}>
                      {moment(t, 'HH:mm').format('hh:mm A')}
                    </MenuItem>
                  ))}
                </TextField>
              </Grid>

              {/* Date Selection */}
              <Grid item xs={12} sm={6} md={3} lg={2}>
                <Box>
                  <DatePicker
                    label="Select Lesson Dates"
                    inputVariant="outlined"
                    className={classes.formField}
                    onChange={handleDateSelection}
                    disabled={!numberOfLessons || !time}
                    clearable={false}
                    closeOnSelect={false}
                    disableCloseOnSelect={
                      selectedDates.length < parseInt(numberOfLessons)
                    }
                    renderInput={(props) => (
                      <TextField
                        {...props}
                        variant="outlined"
                        fullWidth
                        helperText={
                          numberOfLessons
                            ? `Click to select dates for each lesson (${selectedDates.length}/${numberOfLessons} selected)`
                            : 'Select number of lessons'
                        }
                      />
                    )}
                  />
                </Box>
              </Grid>

              {/* Tutor */}
              <Grid item xs={12} sm={6} md={3} lg={2}>
                <TextField
                  select
                  label="Tutor"
                  variant="outlined"
                  className={classes.formField}
                  value={selectedTutorId}
                  onChange={(e) => setSelectedTutorId(e.target.value)}
                  disabled={!numberOfLessons || !time}>
                  {tutors.map((tutor) => (
                    <MenuItem key={tutor.tutorId} value={tutor.tutorId}>
                      {tutor.profile.name}
                    </MenuItem>
                  ))}
                </TextField>
              </Grid>

              {/* Select Lesson Material Button */}
              <Grid item xs={12} sm={6} md={3} lg={2}>
                <Button
                  className={classes.button}
                  onClick={() => setUpdateDialogOpen(true)}
                  variant="contained"
                  disabled={
                    !selectedTutorId ||
                    selectedDates.length !== parseInt(numberOfLessons || 0) ||
                    !time ||
                    !numberOfLessons
                  }
                  color="primary"
                  fullWidth>
                  Select Material
                </Button>
              </Grid>
              {/* Repeat Checkbox */}
              <Grid item xs={12} sm={6} md={3} lg={2}>
                <FormGroup>
                  <FormControlLabel
                    control={
                      <Checkbox
                        checked={repeatGroupSession}
                        onChange={(e) => {
                          setRepeatGroupSession(e.target.checked);
                          if (!e.target.checked) {
                            setNumberOfRepetitions(1);
                          }
                        }}
                        name="repeatGroupSession"
                        color="primary"
                        disabled={!numberOfLessons || !time}
                      />
                    }
                    label="Repeat "
                  />
                </FormGroup>
              </Grid>
              {repeatGroupSession && (
                <Grid item xs={12} sm={6} md={3} lg={2}>
                  <TextField
                    select
                    label="Number of Repetitions"
                    variant="outlined"
                    className={classes.formField}
                    value={numberOfRepetitions}
                    onChange={(e) =>
                      setNumberOfRepetitions(Number(e.target.value))
                    }
                    disabled={!numberOfLessons || !time}>
                    {Array.from({ length: 20 }, (_, i) => i + 1).map((num) => (
                      <MenuItem key={num} value={num}>
                        {num}
                      </MenuItem>
                    ))}
                  </TextField>
                </Grid>
              )}

              {/* Selected Materials (moved below lesson dates) */}
              {selectedLessons.length > 0 && (
                <Grid item xs={12}>
                  <Paper
                    elevation={1}
                    style={{
                      padding: '8px',
                      marginTop: '8px',
                      backgroundColor: '#f5f5f5',
                      border: '1px solid #e0e0e0'
                    }}>
                    <Typography
                      variant="subtitle2"
                      color="primary"
                      style={{ marginBottom: '4px', fontWeight: 600 }}>
                      Selected Materials:
                    </Typography>
                    <Box display="flex" flexWrap="wrap" gap={0.5}>
                      {selectedLessons.map((lesson, index) => (
                        <Chip
                          key={index}
                          label={`${lesson.course} - ${lesson.lesson}`}
                          size="small"
                          color="primary"
                          variant="outlined"
                          style={{ margin: '2px' }}
                        />
                      ))}
                    </Box>
                  </Paper>
                </Grid>
              )}

              {/* Selected Dates Display */}
              {selectedDates.length > 0 && (
                <Grid item xs={12}>
                  <Paper
                    elevation={1}
                    style={{
                      padding: '12px',
                      marginTop: '8px',
                      backgroundColor: '#f5f5f5',
                      border: '1px solid #e0e0e0'
                    }}>
                    <Typography
                      variant="subtitle2"
                      color="primary"
                      style={{ marginBottom: '8px', fontWeight: 600 }}>
                      Selected Lesson Dates ({selectedDates.length}/
                      {numberOfLessons}):
                    </Typography>
                    <Box display="flex" flexWrap="wrap" gap={1}>
                      {selectedDates.map((date, index) => (
                        <Chip
                          key={index}
                          label={`Lesson ${index + 1}: ${moment(date).format(
                            'MMM DD, YYYY'
                          )}`}
                          onDelete={() => handleRemoveDate(index)}
                          size="small"
                          color="primary"
                          variant="outlined"
                          style={{
                            margin: '2px',
                            backgroundColor: '#e3f2fd',
                            borderColor: '#2196f3'
                          }}
                        />
                      ))}
                    </Box>
                    {selectedDates.length < parseInt(numberOfLessons) && (
                      <Typography
                        variant="caption"
                        color="textSecondary"
                        style={{ marginTop: '8px', display: 'block' }}>
                        Need to select{' '}
                        {parseInt(numberOfLessons) - selectedDates.length} more
                        date(s)
                      </Typography>
                    )}
                  </Paper>
                </Grid>
              )}

              {/* Number of Repetitions - Only show when repeat is checked */}
            </Grid>

            {/* Action Buttons */}
            <Box mt={3} display="flex" gap={2} flexWrap="wrap">
              <Button
                className={classes.addGroup}
                onClick={addGroupSession}
                disabled={!isFormValid || loading}
                variant="contained"
                color="secondary"
                size="large">
                {loading ? 'Adding...' : 'Add Group Session'}
              </Button>
              <Button
                className={classes.worldClock}
                onClick={() => {
                  window.open(
                    'https://www.worldtimebuddy.com/clock-widget',
                    '_blank'
                  );
                }}
                variant="outlined"
                color="secondary"
                size="large">
                World Clock
              </Button>
            </Box>
          </PortletContent>
        </Portlet>
      </Container>
    </>
  );
};

export default GroupSessions;