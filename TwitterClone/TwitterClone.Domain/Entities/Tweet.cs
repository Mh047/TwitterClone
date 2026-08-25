
namespace TwitterClone.Domain.Entities
{
    public class Tweet : BaseEntity, I_Likable
    {

        private Guid _userId;
        private string _content;
        
        public Tweet(string Content) : base(Guid.NewGuid())
        {
            _content = Content;
        }

        public Tweet(Guid userId, string content) : base(Guid.NewGuid())
        {
            _userId = userId;
            _content = content;
        }

        public void AddContent(string Content)
        {
            _content = Content;
        }

        public void AddContent(Guid userId, string Content)
        {
            _userId = userId;
            _content = Content;
        }

        public Guid AuthorId
        {
            get { return _userId; }
        }
        public string Content
        {
            get { return _content; }
            set { _content = value; }
        }

        public bool CanBeLiked()
        {
            return true;
        }
    }

}
