using GTWorldAPI.Models;

namespace GTWorldAPI.Services; 

public class AccessTokenService : IAccessToken{
    private const string _alg = "HmacSHA256";
    private const string _salt = "rz8LuOtFBXphj9WQfvFh";
    /*public Token GenerateToken(string userId, string deviceId, int type) {
        try {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(deviceId)) {
                return null;
            }
            string token = Guid.NewGuid().ToString();
            DateTime issuedOn = DateTime.Now;
            DateTime expire = DateTime.Now.AddSeconds(Convert.ToDouble("-600"));
            DateTime expiredOn = DateTime.Now.AddSeconds(
                Convert.ToDouble(/*ConfigurationManager.AppSettings["AuthTokenExpiry"])#1#"600"));
            var tokendomain = new TokenEntity {
                UserId = userId,
                DeviceId = deviceId,
                AuthToken = token,
                DateIssued = issuedOn,
                ExpiryDate = expiredOn,
                AuthDefault = type,
                Status = "ACTIVE",
                LastTransactionType = "Authentication"
            };

            /*using (var dba = new GTWDbContext()) {
                var exist = dba.TokenEntities.ToList().Where(k => k.UserId == userId && k.DeviceId == deviceId && k.Status == "ACTIVE");
                IEnumerable<TokenEntity> tokenEntities = exist as IList<TokenEntity> ?? exist.ToList();
                if (tokenEntities.Any())
                {
                    foreach (var a in tokenEntities)
                    {
                        a.ExpiryDate = DateTime.Now;
                        a.Status = "EXPIRED";
                        dba.TokenEntities.AddOrUpdate(a);
                        dba.SaveChanges();
                    }
                }

                dba.TokenEntities.Add(tokendomain);
                dba.SaveChanges();
            }#1#

            //using (var db = new GtworldDbContext())
            //{
            //    db.TokenEntities.Add(tokendomain);
            //    db.SaveChanges();
            //}

            var tokenModel = new Token {
                UserId = userId,
                DeviceId = deviceId,
                DateIssued = issuedOn,
                ExpiryDate = expiredOn,
                AuthToken = token
            };

            return tokenModel;
        }
        catch (Exception ex) {
            
            return null;
        }
    }*/
}