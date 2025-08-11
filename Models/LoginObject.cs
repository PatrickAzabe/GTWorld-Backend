namespace GTWorldAPI.Models; 

public class LoginObject {
    public string UserId { get; set; }
    public string Password { get; set; }
    public string PhoneToken { get; set; }

    public LoginObject() {
        
    }
}