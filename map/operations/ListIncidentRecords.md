<!-- Generated file — do not edit; regenerated with the SDK. -->

# ListIncidentRecords — operations

Accessor: `client.ListIncidentRecords` · Source: `src/AmazonIncidentManager/Api/ListIncidentRecords.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListIncidentRecordsInvoke

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListIncidentRecordsInvoke(ListIncidentRecordsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListIncidentRecordsOutput`
- **Error**: `ApiException<ListIncidentRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIncidentRecordsOperationRequest` | `src/AmazonIncidentManager/Requests/ListIncidentRecords/ListIncidentRecordsOperationRequest.cs` |
| `ListIncidentRecordsRequest` | `src/AmazonIncidentManager/Models/ListIncidentRecordsRequest.cs` |
| `ListIncidentRecordsOutput` | `src/AmazonIncidentManager/Models/ListIncidentRecordsOutput.cs` |
| `ListIncidentRecordsError` | `src/AmazonIncidentManager/Errors/ListIncidentRecordsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

