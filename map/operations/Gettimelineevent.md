<!-- Generated file — do not edit; regenerated with the SDK. -->

# Gettimelineevent — operations

Accessor: `client.Gettimelineevent` · Source: `src/AmazonIncidentManager/Api/Gettimelineevent.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetTimelineEvent

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetTimelineEvent(GetTimelineEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IncidentRecordArn`, `EventId`
- **Query params (wire ← C#)**: `incidentRecordArn` ← `IncidentRecordArn`, `eventId` ← `EventId`
- **Returns**: `GetTimelineEventOutput`
- **Error**: `ApiException<GetTimelineEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTimelineEventRequest` | `src/AmazonIncidentManager/Requests/Gettimelineevent/GetTimelineEventRequest.cs` |
| `GetTimelineEventOutput` | `src/AmazonIncidentManager/Models/GetTimelineEventOutput.cs` |
| `GetTimelineEventError` | `src/AmazonIncidentManager/Errors/GetTimelineEventError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIncidentManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

