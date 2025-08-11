using GTWorldAPI.Models;

namespace GTWorldAPI.Services; 

public interface IAuthentication {
    string Login(object dto);
    string ValidateUser(string uid, string password, string devUID, bool ISGTWorld = false);
    LoginProfile? LoginWithToken(LoginObject loginObject);
}