using System.Security.Cryptography;
using System.Text;
using GTBSecure;

namespace GTWorldAPI.Utils; 

public static class SecureUtil {
    public static string Encrypt(string request) {
        return Secure.GTBEncrypt(request);
    }

    public static string Decrypt(string request) {
        return Secure.GTBDecrypt(request);
    }

    public static string EncryptString(string req) {
        return Secure.EncryptString(req);
    }

    public static string DecryptString(string req) {
        return Secure.DecryptString(req);
    }
    
    public static string DecryptText(string data) {
        var cspParams = new CspParameters { ProviderType = 1 };
        var rsaProvider = new RSACryptoServiceProvider();
        var sr = new StringReader("<RSAParameters xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><Exponent>AQAB</Exponent><Modulus>aX5NGCug5kdXhgO74P8UDM/slV4BwrJ8947iAvHJuvVDligc4LFcSR6Vvlvu0xpZZGPUVc4KCUrONSW58q/PTlsZ3pOl3yWNkp0s8PExBMkSAkfczzF+UKsv1tnTj2OBWtiEc8XDaa2m6gxJkO/q+vFFt7YHIMxs8P4gZVTBHqursoJbLGki7EOoLrtNxD8CXWVh7TXyQg6jFzg3HQLjF9WZRiD9wZXPVX9sK7X0krcQBf3NgDppNh9rBVUryYtEGa7lVWApsE6NOBJhRzZg4ciiIUb7nUAWR6GhTaAXjAH6tp0iyj6CLvlCZ6qmm4cz3oIJxTqnh1xa4eqIB23+o17WiAuqlC+hpHkrWccZtLdW0oPUbIg7Rd9cOkzkYgUGPj0brKGfrImvfNZDiEQyAqRq0ERUn4W9YrlclH7VWc0UPdTPvTOcWwNHYJSth7LwMyr77hrnGYF/IGjf76+yog1ppN99ebS65CcNlBedDUPI/Rx4TqKg92236pp4coPO3rPL6OVVxl7lEhLZRBADjt2fEzvoVaf/xXnVh0VEpHWV1lJWhsu0H3mEajIOvZC07afOUquAdBpXDcjCVGrVkgt0yQPXVz7RVrjy96mtLoZ4xYumdFGG1fDj7CT3Yx7DtIOhD86rJtPtd9Vmwh8doN/mjnPbMyRSjYHU4X9btV8=</Modulus><Exponent>AQAB</Exponent><P>uj/i/7S1qwxovGQrkB07cMHvWAwcK4PGHCOJLvC5PSbkQC6NxQFlm8h0CncPxhRpjbd6cErL5hHq4Vl49kvRhrPQFv2Qe1coGdTg5DGQBUPnx65Hevw70cHU9pks6H+vPczAvy9VtjiAh2ELVDOCIubYxXqMCd4q2t89x2lrE8guoLkzIkn8+G86cw3iRO6/QeawVGAQFqk/mkVE2syMP7oEloomC2OeiV009uvWoroCO2sCcBs7eDvODkzPIxvqtiUilzEGjyqxXx6iOuCVi+awVWl5Uyi3QYYiotLw8a26lpx/kxkeCSFFVPhrxJmx0Y1jAbepgyaXRTY8Qkunbw==</P><Q>kQAok48c4ileUDSgn9L2goq+10RBTXvgtknrRGGZKNmzRPdKjfWKU03pomZunkb7cpfkiShfWeElLwPInp7RrV2uj5w33Ly99+8KZ9RZmTigpIz7gJQO/X3SMxBVuHP6odjZ3/AAb1BgBpQhTFfb1/zjcdWjm/Y8Eds8HJJf6JyQc23zD/1PHXB4Ci4tfFv8lzX2FxxuAMPRMn9sC7JZjQq/DHXgo3YBbEAc3Tf87VHsZXGc9OnBTAgOjolsqsKqTKpWxrvIq2TiaR8k56NXLjbrIFzRPuPMoQysd1GrtrEEYJMpMtIDqpChII4mtybk6prZ2znQxWk+MvFNVuBZEQ==</Q><DP>XeYxurtPz/HMqBZUhC7ItfuAgMJyPVoNOkiMNDc3HOaLsvQFk6o1oQm5v0DxmerWoJU9THnZPKAR7BUg0AO/mgrzwXOLMTPqysMxsrpuIsluhJSQAyhBvGndxYnKQ1mEb0LYdksWCm2IFzjM7mGdnZ0G8uDq01rH/lsImY3DZ1DIeU2FwybMPDBPpov8ZMZ9dGsqwQ9BbTtdDpkXsrvnhYVyJLd3oMxTtGtidY7HQnlHAM/dhcmk/OQh6cG9uLSta7FjNBiKdwmOLSeToN1zZ/ohMp6fhVaEtas7sR1qTl5JMP+rrey+4Nl+S+2G37KhHMYMgWQoOS/umf1S+hWMTw==</DP><DQ>MncEqD6BxfCx42Y9lQJeSxawzsjxlV8M2USmvhjdrkr+Sn1qlDel2dJfAud1jl6T+tEEd/v2G5jxUQiXFSWfQiA9tbuf8ZI654RpcbOFL3924W4zxg9BnFXjB2SjANxUmWmYgojMDfHCSefaIvDdEbHxEthQ5eHwDCLqK+OBv7plx9a3ZpQ5qbxP+vMRX5vAMHxWVrrNSjTcpR+V4ghDhIP98/8+nIVgf2Vc5l0rCQmfJbtB7jdA0A5pyo/noxK3JJGQPAB1Gbm11vJA7OF7YRk6Afxr0uCDgnWfvLNO+Plo1ZfCGe7f2cgWW/c9YDcIKuKT+emIUHyNajtzOE5CkQ==</DQ><InverseQ>eUNvHgggBHUC5KnfS5fln34YNxJfDp69mzCKYgRnRxqvt6jBSGMaukdOWyfUzSJpAoHmfQb3/rED0CLEcYMpGOW7CAK3w9vIebe1lSv68GjCYxSceAE3hHTarWL2eOHtsDgyQFsVYM3z9xcVqheLCumHt+nDwxyVJZK1ff4+bayswFZuoNbIKhuJXnzsQqm2qC9Go+SdY3Njlb2+/o8XhtHCK2DFFm13pfZl6Gk2wzaT0Z5LsIgP+r1WyoxLmRD56bk9Mj2i+KmI9nUVJ5Hl0eiy7D1w4LmSfRA0kg5eTq/yH/MZI+MZgcXfpcBxpkmYs5gcU8v1R93v0oi9qryD7g==</InverseQ><D>Rb+3M2rtODQlPztKxmmAlTQIZX3BRjyC+Z8j+fRpf85YAHjHFxzNOp8ZPMJF9peuUPzcUFspMZmfG261MithspnzUcFnY1HN+AkpxKiD03kqCg3/hZJgxO9acwCUq3KL/Ue4018HY+DnwkmbflPSllZd1ShqMBpZUUGEo9rU0PWKUT11ELj22SWmljdLJJzQcHXuuEr5wQkyddC6R9k30vNsIvz/KjZl3k6gc4obicG1u3Bipgx4scs2FFGK4PfOb/i+MqOhDKvzHQayAMaIaeAgqkXnaMINuRC5uLxHtU89t+3PKc8IfgxaBnbDL4PGHLD3ysqMJ6g9gq9xfxAP0pOG5QcqUY6VKNJ3V1yBmq8JUZn7soVM001WtcOzmdZ3gxKQW+4iDIlfAkZ5679ug84UQuTSifD2445POj/k6xPhyAvCqwFXiJKCa1I9WPyGuXbjpoDTAVjDNORBlPux8h84RdrnIzWzSMO5afdE3xMgWLbqvwpAKq7OYu6VHqMe3IfOBNkkkl+jSN6AESyXcRXDMjTfiKhTB1iCEGqa7gNqMKNzWsM5CCRq8CZwgoUrN2sc9X59dZqYl+NFd8SYXRaRTkcR+RpvbHeAJPTIp3N5Nys9ifzK4GQM51nXoFZ5TAyukgQsCXeVSvoMHRMzGdgmJoXURGAwr0Pes4ZDNqE=</D></RSAParameters>");
        //we need a deserializer
        var xs = new System.Xml.Serialization.XmlSerializer(typeof(RSAParameters));
        //get the object back from the stream
        var privateKeys = (RSAParameters)xs.Deserialize(sr);
        rsaProvider.ImportParameters(privateKeys);

        var plainBytes = rsaProvider.Decrypt(Convert.FromBase64String(data), false);
        var plainText = Encoding.UTF8.GetString(plainBytes, 0, plainBytes.Length);
        return plainText;
    }
}