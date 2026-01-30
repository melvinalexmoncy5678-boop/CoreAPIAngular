namespace CoreAPIAngular.Models
{
    public class UserCls
    {
        public int uid { get; set; }
        public string? name { get; set; }
        public int age { get; set; }
        public string? addr { get; set; }
        public string? email { get; set; }

        //for DB
        public string? photo { get; set; }
        public string? uname { get; set; }
        public string? password { get; set; }
    }
    public class UserCreateDTO
    {
        public string? name { get; set; }
        public int age { get; set; }
        public string? addr { get; set; }
        public string? email { get; set; }

        //get uploaded image for save
        public IFormFile? path { get; set; }
        public string? uname { get; set; }
        public string? password { get; set; }
    }

    public class UserLoginDTO
    {
        public string? uname { get; set; }
        public string? password { get; set; }
    }
}
