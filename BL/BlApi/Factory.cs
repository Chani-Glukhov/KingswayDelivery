using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi;

/// <summary>
/// class factory to get instance of BL
/// </summary>
public static class Factory
{
    /// <summary>
    /// get instance of BL
    /// </summary>
    /// <returns></returns>
    public static IBl Get() => new BlImplementation.Bl();
}
