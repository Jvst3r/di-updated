using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagCloudContainer.Models
{
    public record WordData(string Word,
    int Frequency,
    double? RelativeSize = null);
   
}
