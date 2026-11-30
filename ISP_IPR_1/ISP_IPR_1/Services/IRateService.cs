namespace ISP_IPR_1.Services;

public interface IRateService
{
    IEnumerable<Rate> GetRates(DateTime date);
}