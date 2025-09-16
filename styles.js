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
    height: '100vh', // Equal height with signup container
    [theme.breakpoints.down('md')]: {
      display: 'none'
    }
  },
  quote: {
    height: '100%', // Full height to match signup section
    display: 'flex',
    justifyContent: 'center',
    alignItems: 'center',
    backgroundColor: '#000000',
    backgroundImage:
      'linear-gradient(rgba(0, 0, 0, 0.6), rgba(0, 0, 0, 0.6)), url(https://img.lovepik.com/original_origin_pic/18/05/05/a91e5cdca3aff92d51f588c752287031.png_wh300.png)',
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
    height: '100vh', // Equal height with quote container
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
  },
  // Updated PTE features list styles
  pteTextList: {
    marginTop: theme.spacing(5),
    padding: `0 ${theme.spacing(4)}px`,
    textAlign: 'center', // Center alignment like Welcome section
    display: 'flex',
    flexDirection: 'column',
    alignItems: 'center', // Center the content
    maxWidth: '500px', // Constrain width for better centering
    margin: '0 auto', // Center the container itself
  },
  pteRow: {
    display: 'flex',
    flexDirection: 'row',
    justifyContent: 'center', // Center items in each row
    gap: theme.spacing(4), // Space between items in same row
    marginBottom: theme.spacing(2),
    width: '100%',
    [theme.breakpoints.down('sm')]: {
      flexDirection: 'column', // Stack on mobile
      gap: theme.spacing(1.5)
    }
  },
  pteItem: {
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'flex-start',
    fontSize: '1.3rem', // Larger text size to match Welcome proportions
    fontWeight: 500,
    color: '#ffffff', // White text as requested
    lineHeight: 1.4,
    minWidth: '200px', // Ensure consistent spacing
    [theme.breakpoints.down('sm')]: {
      justifyContent: 'center',
      minWidth: 'auto'
    }
  },
  tick: {
    color: theme.palette.primary.main, // Keep consistent tick color
    marginRight: theme.spacing(1.5),
    fontSize: '1.2rem',
    fontWeight: 'bold'
  }
});