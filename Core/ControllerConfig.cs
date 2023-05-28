namespace MgSoftDev.IndustrialController.Core;

public class ControllerConfig
{
    #region Controller Properties

    public bool CacheEnable                { get; set; }
    public int  ControllerMaxEventLogQueue { get; set; } = 100;

    #endregion

    #region Tags Properties

    public bool TagCacheEnable            { get; set; }
    public int  TagMaxHistoryChangesQueue { get; set; } = 100;
    public int  TagMaxEventLogQueue       { get; set; } = 100;

    #endregion

    #region Controller Methods

    public ControllerConfig SetCacheEnable(bool value = true)
    {
        CacheEnable = value;

        return this;
    }

    public ControllerConfig SetControllerMaxEventLogQueue(int value)
    {
        ControllerMaxEventLogQueue = value;

        return this;
    }

    #endregion

    #region Tags Methods

    public ControllerConfig SetTagCacheEnable(bool value = true)
    {
        TagCacheEnable = value;

        return this;
    }

    public ControllerConfig SetTagMaxHistoryChangesQueue(int value)
    {
        TagMaxHistoryChangesQueue = value;

        return this;
    }

    public ControllerConfig SetTagMaxEventLogQueue(int value)
    {
        TagMaxEventLogQueue = value;

        return this;
    }

    #endregion
}
