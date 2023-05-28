using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using MgSoftDev.Returning;

namespace MgSoftDev.IndustrialController.Core;

public abstract class ControllerFactory
{
    /// <summary>
    /// Create a new instance of ControllerFactory <br/>
    /// Note: The cache is disabled by default <br/>
    /// </summary>
    /// <param name="cacheEnable"></param>
    /// <param name="tagCacheEnable"></param>
    public ControllerFactory(bool cacheEnable, bool tagCacheEnable)
    {
        CacheEnable    = cacheEnable;
        TagCacheEnable = tagCacheEnable;
    }

    #region Fields

    protected          object                                   _Lock             = 1;
    protected readonly ConcurrentDictionary<string, Controller> _ControllersCache = new();

    #endregion

    public bool CacheEnable    { get; }
    public bool TagCacheEnable { get; }


    #region Methods

    #region Virtual Methods

    public IReadOnlyList<Controller> GetControllers()
    {
        lock ( _Lock )
        {
            return _ControllersCache.Values.ToList();
        }
    }

    public virtual Returning<Controller> New(ControllerConnection connectionParameters)
    {
        lock ( _Lock )
        {
            return Returning<Controller>.Try(()=>
            {
                if (connectionParameters == null) return Returning.Returning.Error("connectionParameters is null");

                if (!CacheEnable)
                {
                    return NewInternal(connectionParameters);
                }
                else
                {
                    var id = connectionParameters.ConnectionString;

                    if (_ControllersCache.TryGetValue(id, out var controller))
                    {
                        return controller;
                    }
                    else
                    {
                        controller = NewInternal(connectionParameters);
                        _ControllersCache.TryAdd(id, controller);

                        return controller;
                    }
                }
            });
        }
    }

    #endregion

    #region Abstract Methods

    /// <summary>
    /// Use this method to create a new controller provider <br/>
    /// Note: This method is called by the New method <br/>
    /// Note: This method is called from a lock, so it is thread safe. <br/>
    /// Note: Not use try/catch, it will be handled by the caller. <br/>
    /// Note: The cache is controlled by the New method <br/>
    /// </summary>
    /// <param name="connectionParameters"></param>
    /// <returns></returns>
    protected abstract Controller NewInternal(ControllerConnection connectionParameters);

    #endregion

    #endregion
}
