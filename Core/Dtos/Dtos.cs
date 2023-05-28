using System;

namespace MgSoftDev.IndustrialController.Core.Dtos;

public record TagHistoryChangeDto(DateTime Date, object Value, ITag.ValueChangeType ValueChangeType);

public record EventLogDto(DateTime Date, string EventName, bool HasError, string Description );
