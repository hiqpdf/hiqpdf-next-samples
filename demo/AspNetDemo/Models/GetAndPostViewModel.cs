namespace HiQPdf_Next_AspNetDemo.Models
{
    public class GetAndPostViewModel
    {
        public string Url { get; set; } = "http://www.hiqpdf.com/Request_Data_Display/";
        public string HttpMethod { get; set; } = "Get";

        public string Param1Name { get; set; } = "Param1";
        public string Param1Value { get; set; } = "Value1";

        public string Param2Name { get; set; } = "Param2";
        public string Param2Value { get; set; } = "Value2";

        public string Param3Name { get; set; } = "Param3";
        public string Param3Value { get; set; } = "Value3";

        public string Param4Name { get; set; } = "Param4";
        public string Param4Value { get; set; } = "Value4";

        public string Param5Name { get; set; } = "Param5";
        public string Param5Value { get; set; } = "Value5";
    }
}