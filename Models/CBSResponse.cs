namespace GTWorldAPI.Models; 

public enum CBSResponse {
    PENDING,
    SUCCESSFUL,
    FAILED,
    UNKNOWN,
    RETRIABLE,
    CONNECTION_DOWN
}