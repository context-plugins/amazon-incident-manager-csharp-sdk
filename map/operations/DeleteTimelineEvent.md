<!-- Generated file — do not edit; regenerated with the SDK. -->

# DeleteTimelineEvent — operations

Accessor: `client.DeleteTimelineEvent` · Source: `src/AmazonIncidentManager/Api/DeleteTimelineEvent.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteTimelineEventInvoke

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTimelineEventInvoke(DeleteTimelineEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteTimelineEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTimelineEventOperationRequest` | `src/AmazonIncidentManager/Requests/DeleteTimelineEvent/DeleteTimelineEventOperationRequest.cs` |
| `DeleteTimelineEventRequest` | `src/AmazonIncidentManager/Models/DeleteTimelineEventRequest.cs` |
| `DeleteTimelineEventError` | `src/AmazonIncidentManager/Errors/DeleteTimelineEventError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

