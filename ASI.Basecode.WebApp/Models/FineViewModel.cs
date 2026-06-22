using System;
using System.Collections.Generic;

namespace ASI.Basecode.WebApp.Models
{
    public class FineViewModel
    {
        public Guid Id { get; set; }
        public string BookTitle { get; set; }
        public string FineType { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal Amount { get; set; }
        public bool IsPaid { get; set; }
    }

    public class FineBreakdownViewModel
    {
        public List<FineViewModel> Fines { get; set; } = new();
        public decimal TotalUnpaid { get; set; }
    }

    public class PageHeaderViewModel
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
    }

    public class SettingFieldViewModel
    {
        public string Label { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public string InputType { get; set; } = "text";
        public string Icon { get; set; }
    }
}