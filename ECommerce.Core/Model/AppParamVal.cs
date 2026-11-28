using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class AppParamVal : ModelBase
    {
        public string ParamName  { get; set; }
        public string? Descr  { get; set; }
        public string ParamCode  { get; set; }
        public int ParamId  { get; set; }
        public string TableName { get; set; }
        public string ColumnName  { get; set; }
        public DateTime? SDate  { get; set; }
        public DateTime? EDate  { get; set; }
    }
}
