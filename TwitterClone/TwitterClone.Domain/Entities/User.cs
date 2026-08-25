namespace TwitterClone.Domain.Entities
{
    public class User : BaseEntity, IFollowable, INotifiable
    {
    
        private string _firstName;
        private string _lastName;
        private string _email;

        public User() : base (Guid.NewGuid())
        {
        }

        public string Firstname
        {
            get { return _firstName; }
            set { _firstName  = value; }
        }
        public string Lastname
        {
            get { return _lastName; }
            set { _lastName = value; }
        }
        public string Email
        {
            get { return _email; }
        }

        private List<Guid> _followes = new List<Guid>();
        private List<Guid> _inComingnotifications = new List<Guid>();


        public void Follow(Guid userId)
        {
            if (!_followes.Contains(userId))
            {
                _followes.Add(userId);
            }
        }
        public void Unfollow(Guid userId)
        {
            if (_followes.Contains(userId))
            {
                _followes.Remove(userId);
            }
        }
        public void AddNotification(Guid notificationId)
        {
            if (!_inComingnotifications.Contains(notificationId))
            {
                _inComingnotifications.Add(notificationId);
            }
        }

    }
}
