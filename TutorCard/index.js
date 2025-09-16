// Material UI imports
import { Typography, Avatar, withStyles } from '@material-ui/core';

// Import lab components
import { Skeleton, Rating } from '@material-ui/lab';

// Portlet items
import { Portlet, PortletContent, PortletFooter } from 'components';

// Initials helper
import { getInitials } from 'helpers';

// Style
import styles from './styles';

// Custom styled rating
const StyledRating = withStyles((theme) => ({
  iconFilled: {
    color: theme.palette.text.secondary
  },
  iconHover: {
    color: '#84a2c1'
  }
}))(Rating);

function TutorCard(props) {
  const { classes, loading, tutor } = props;
  return (
    <Portlet className={classes.root}>
      <PortletContent className={classes.tutorContent}>
        {loading ? (
          <Skeleton variant="circle" className={classes.avatar} />
        ) : (
          <Avatar
            src={tutor.profile.image}
            alt={tutor.profile.name}
            className={classes.avatar}>
            <Typography variant="h3" style={{ color: 'white' }}>
              {getInitials(tutor.profile.name || '')}
            </Typography>
          </Avatar>
        )}
        {loading ? (
          <div className={classes.tutorInfo}>
            <Skeleton className={classes.skeletonName} />
            <Skeleton className={classes.skeletonNationality} />
          </div>
        ) : (
          <div className={classes.tutorInfo}>
            <Typography variant="h4" className={classes.tutorName}>
              {tutor.profile.name}
            </Typography>
            <Typography variant="subtitle1" className={classes.tutorCountry}>
              {tutor.profile.nationality}
            </Typography>
          </div>
        )}
      </PortletContent>
      <PortletFooter className={classes.footer}>
        {loading ? (
          <>
            <Skeleton width="30%" height="21px" />
            <Skeleton className={classes.skeletonRating} />
          </>
        ) : (
          <>
            {/* eslint-disable-next-line react/jsx-one-expression-per-line */}
            <Typography>{tutor.rating.num} ratings</Typography>
            <div className={classes.rating}>
              <StyledRating
                readOnly
                size="small"
                precision={0.1}
                value={tutor.rating.avg}
              />
            </div>
          </>
        )}
      </PortletFooter>
    </Portlet>
  );
}

export default withStyles(styles)(TutorCard);