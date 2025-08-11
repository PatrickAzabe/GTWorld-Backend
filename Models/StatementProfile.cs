namespace GTWorldAPI.Models; 

public class StatementProfile {
    public string Account { get; set; }
    public Debits Debits { get; set; }
    public Credits Credits { get; set; }
    public List<TransactionMovements> Movements { get; set; }
}

public class TransactionMovements {
    public string ValueDate { get; set; }
    public string Flag { get; set; }
    public string Amount { get; set; }
    public string Description { get; set; }
    public string Remarks { get; set; }
}

public class Credits {
    public string Volume { get; set; }
    public string Value { get; set; }
}

public class Debits {
    public string Volume { get; set; }
    public string Value { get; set; }
}