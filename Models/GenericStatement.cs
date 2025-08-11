namespace GTWorldAPI.Models; 

public class GenericStatement {
    public IEnumerable<object> QueriedTransactions { get; set; }
    public Balances Balances { get; set; }
    public Debits Debits { get; set; }
    public Credits Credits { get; set; }
}

public class Balances {
    public Opening OpeningBalance { get; set; }
    public Closing ClosingBalance { get; set; }
    public class Opening {
        public string Date { get; set; }
        public string Balance { get; set; }
    }
    
    public class Closing {
        public string Date { get; set; }
        public string Balance { get; set; }
    }
}

public class GenericTransaction {
    public bool IsDebit { get; set; }
    public string Date { get; set; }
    public string Reference { get; set; }
    public string Debit { get; set; }
    public string Credit { get; set; }
    public string Balance { get; set; }
    public string OriginBranch { get; set; }
    public string Description { get; set; }
    public string Remarks { get; set; }
}