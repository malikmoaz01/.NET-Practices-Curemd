import red from '@material-ui/core/colors/red';

export default (theme) => ({
  root: {
    backgroundColor: theme.palette.background.default,
    height: '100vh'
  },
  loading: {
    height: '100vh',
    display: 'flex',
    flexDirection: 'column',
    alignItems: 'center',
    justifyContent: 'center'
  },
  grid: {
    height: '100vh'
  },
  quoteContainer: {
    [theme.breakpoints.down('md')]: {
      display: 'none'
    }
  },
  quote: {
    backgroundColor: '#000000', // Keep background black as requested
    height: '100%',
    display: 'flex',
    justifyContent: 'center',
    alignItems: 'center',
    // Add dark/black-themed background image
    backgroundImage: 'linear-gradient(rgba(0, 0, 0, 0.6), rgba(0, 0, 0, 0.6)), url(https://images.unsplash.com/photo-1451187580459-43490279c0fa?ixlib=rb-4.0.3&auto=format&fit=crop&w=1920&q=80)',
    backgroundSize: 'cover',
    backgroundRepeat: 'no-repeat',
    backgroundPosition: 'center',
    position: 'relative'
  },
  quoteInner: {
    textAlign: 'center',
    flexBasis: '600px', // Match container size with signup page
    maxWidth: '600px',
    padding: theme.spacing(4),
    position: 'relative',
    zIndex: 1
  },
  quoteText: {
    color: '#ffffff', // White text for contrast against black background
    fontWeight: 300,
    marginBottom: theme.spacing(3)
  },
  name: {
    marginTop: theme.spacing(3),
    marginBottom: theme.spacing(4),
    color: '#ffffff' // White text for contrast
  },
  bio: {
    color: theme.palette.text.secondary
  },
  // PTE Container and Cards
  pteContainer: {
    display: 'flex',
    flexDirection: 'column',
    gap: theme.spacing(2), // Consistent spacing between items
    marginTop: theme.spacing(4),
    width: '100%'
  },
  pteCard: {
    backgroundColor: 'rgba(255, 255, 255, 0.95)', // Semi-transparent white background
    borderRadius: theme.spacing(1),
    transition: 'all 0.3s ease',
    '&:hover': {
      backgroundColor: 'rgba(255, 255, 255, 1)',
      transform: 'translateY(-2px)',
      boxShadow: theme.shadows[8]
    }
  },
  pteCardContent: {
    padding: `${theme.spacing(2)}px ${theme.spacing(3)}px !important`, // Consistent padding
    textAlign: 'center'
  },
  pteText: {
    color: theme.palette.primary.main,
    fontWeight: 500,
    fontSize: '1.1rem'
  },
  contentContainer: {},
  content: {
    height: '100%',
    display: 'flex',
    flexDirection: 'column'
  },
  contentHeader: {
    display: 'flex',
    alignItems: 'center',
    paddingTop: theme.spacing(5),
    paddingBototm: theme.spacing(2),
    paddingLeft: theme.spacing(2),
    paddingRight: theme.spacing(2)
  },
  logoImage: {
    marginLeft: theme.spacing(4)
  },
  contentBody: {
    flexGrow: 1,
    display: 'flex',
    alignItems: 'center',
    [theme.breakpoints.down('md')]: {
      justifyContent: 'center'
    }
  },
  form: {
    paddingLeft: 100,
    paddingRight: 100,
    paddingBottom: 125,
    flexBasis: 700, // Match container size with signup page
    [theme.breakpoints.down('sm')]: {
      paddingLeft: theme.spacing(2),
      paddingRight: theme.spacing(2)
    }
  },
  formHeader: {
    display: 'flex',
    flexDirection: 'row',
    alignItems: 'center',
    marginTop: theme.spacing(3)
  },
  socialButtons: {
    marginTop: theme.spacing(2.5)
  },
  twitterButton: {
    color: 'white',
    backgroundColor: '#3ab3fc',
    '&:hover': {
      backgroundColor: '#148fd9'
    }
  },
  socialIcon: {
    marginRight: theme.spacing(1)
  },
  sugestion: {
    marginTop: theme.spacing(2)
  },
  textField: {
    marginTop: theme.spacing(2)
  },
  signInButton: {
    margin: theme.spacing(2, 0)
  },
  errorText: {
    color: red[500],
    marginBottom: theme.spacing(3)
  },
  spacer: {
    flexGrow: 1
  },
  subtitle: {
    marginTop: theme.spacing(0.5)
  },
  logo: {
    marginBottom: theme.spacing(6)
  }
});