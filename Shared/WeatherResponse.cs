using Models.JsonSystemText;
using System;

namespace BlazorApp.Shared
{
    public class ServerFunc2Response
    {
        public SampleRecord[] Forecasts { get; set; } = Array.Empty<SampleRecord>();
    }
}
