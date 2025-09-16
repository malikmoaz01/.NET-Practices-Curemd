export default (theme) => ({
  root: {
    transition: 'all 200ms cubic-bezier(0, 0, 0, 0.98)',
    height: '145px',
    '&:hover': {
      opacity: '0.6',
      transform: 'scale(1.04)',
      '&:active': {
        opacity: '0.8',
        transform: 'scale(1.02)'
      }
    }
  },
  tutorContent: {
    display: 'flex',
    flexDirection: 'row',
    alignItems: 'flex-start',
    gap: '8px' // 8px spacing as requested
  },
  avatar: {
    width: '70px',
    height: '70px',
    flexShrink: 0 // Prevent avatar from shrinking
  },
  tutorInfo: {
    display: 'flex',
    flexDirection: 'column',
    flexGrow: 1,
    textAlign: 'left'
  },
  tutorName: {
    marginBottom: theme.spacing(0.5)
  },
  tutorCountry: {
    color: theme.palette.text.secondary,
    marginTop: 0
  },
  rating: {
    marginTop: 'auto',
    alignSelf: 'flex-end'
  },
  spacer: {
    flexGrow: '1'
  },
  footer: {
    display: 'flex',
    justifyContent: 'space-between',
    '& .MuiSkeleton-text': {
      marginTop: 0,
      marginBottom: 0
    }
  },
  skeletonName: {
    height: '20px',
    width: '80%',
    marginTop: 0,
    marginBottom: theme.spacing(0.75)
  },
  skeletonNationality: {
    height: '20px',
    width: '60%',
    marginTop: 0,
    marginBottom: 0
  },
  skeletonRating: {
    height: '20px',
    width: '50%',
    marginTop: 'auto',
    marginBottom: 0,
    marginLeft: 'auto'
  }
});