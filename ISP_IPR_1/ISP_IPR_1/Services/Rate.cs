namespace ISP_IPR_1.Services;

public class Rate
{
    public int Cur_ID { get; set; }
    public DateTime Date { get; set; }
    public string? Cur_Abbreviation { get; set; }
    public string? Cur_Name { get; set; }
    public int Cur_Scale { get; set; }           
    public double Cur_OfficialRate { get; set; }


    public double BynPerUnit => Cur_Scale == 0 ? 0 : Cur_OfficialRate / Cur_Scale;

    public override string ToString() => Cur_Abbreviation ?? Cur_ID.ToString();
}