<!-- Generated file — do not edit; regenerated with the SDK. -->

# ListTimelineEvents — operations

Accessor: `client.ListTimelineEvents` · Source: `src/AmazonIncidentManager/Api/ListTimelineEvents.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTimelineEventsInvoke

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTimelineEventsInvoke(ListTimelineEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListTimelineEventsOutput`
- **Error**: `ApiException<ListTimelineEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTimelineEventsOperationRequest` | `src/AmazonIncidentManager/Requests/ListTimelineEvents/ListTimelineEventsOperationRequest.cs` |
| `ListTimelineEventsRequest` | `src/AmazonIncidentManager/Models/ListTimelineEventsRequest.cs` |
| `ListTimelineEventsOutput` | `src/AmazonIncidentManager/Models/ListTimelineEventsOutput.cs` |
| `ListTimelineEventsError` | `src/AmazonIncidentManager/Errors/ListTimelineEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

