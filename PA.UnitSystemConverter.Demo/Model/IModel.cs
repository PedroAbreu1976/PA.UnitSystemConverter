using System.Diagnostics.Contracts;

namespace PA.UnitSystemConverter.Demo.Model;

public interface IModel
{
    double Distance { get;  }
    float Temperature { get;  }
    IEnumerable<double?> Distances { get;  }
    
}
