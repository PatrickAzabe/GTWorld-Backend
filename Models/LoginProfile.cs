namespace GTWorldAPI.Models; 

public class LoginProfile {
    public string Token { get; set; }
    public IEnumerable<Profile> Profiles { get; set; }
}