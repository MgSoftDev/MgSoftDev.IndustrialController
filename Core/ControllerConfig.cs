namespace MgSoftDev.IndustrialController.Core;

public class ControllerConfig
{
    #region Controller Properties

    public bool CacheEnable                { get; set; } = true;
    public int  ControllerMaxEventLogQueue { get; set; } = 100;

    #endregion

    #region Tags Properties

    public bool TagCacheEnable            { get; set; }
    public int  TagMaxHistoryChangesQueue { get; set; } = 100;
    public int  TagMaxEventLogQueue       { get; set; } = 100;

    #endregion

    #region Controller Methods

    /// <summary>
    /// Use this method to enable/disable cache for Controller
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public ControllerConfig SetCacheEnable(bool value = true)
    {
        CacheEnable = value;

        return this;
    }

    /// <summary>
    /// Use this method to set max event log queue for Controller
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public ControllerConfig SetControllerMaxEventLogQueue(int value)
    {
        ControllerMaxEventLogQueue = value;

        return this;
    }

    #endregion

    #region Tags Methods

    /// <summary>
    /// Use this method to enable/disable tag cache
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public ControllerConfig SetTagCacheEnable(bool value = true)
    {
        TagCacheEnable = value;

        return this;
    }

    /// <summary>
    /// Use this method to set max history changes queue for tag
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public ControllerConfig SetTagMaxHistoryChangesQueue(int value)
    {
        TagMaxHistoryChangesQueue = value;

        return this;
    }

    /// <summary>
    /// Use this method to set max event log queue for tag
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public ControllerConfig SetTagMaxEventLogQueue(int value)
    {
        TagMaxEventLogQueue = value;

        return this;
    }

    #endregion
}
