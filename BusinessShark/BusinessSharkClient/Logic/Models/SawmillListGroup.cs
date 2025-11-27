namespace BusinessSharkClient.Logic.Models
{
    public partial class SawmillListGroup(string city, string countryFlag, IEnumerable<SawmillListModel> sawmills)
        : List<SawmillListModel>(sawmills)
    {
        public string City { get; set; } = city;
        public string CountryFlag { get; set; } = countryFlag;
    }
}
