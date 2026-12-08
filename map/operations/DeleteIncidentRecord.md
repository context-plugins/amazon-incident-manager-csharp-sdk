<!-- Generated file — do not edit; regenerated with the SDK. -->

# DeleteIncidentRecord — operations

Accessor: `client.DeleteIncidentRecord` · Source: `src/AmazonIncidentManager/Api/DeleteIncidentRecord.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteIncidentRecordInvoke

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIncidentRecordInvoke(DeleteIncidentRecordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteIncidentRecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIncidentRecordOperationRequest` | `src/AmazonIncidentManager/Requests/DeleteIncidentRecord/DeleteIncidentRecordOperationRequest.cs` |
| `DeleteIncidentRecordRequest` | `src/AmazonIncidentManager/Models/DeleteIncidentRecordRequest.cs` |
| `DeleteIncidentRecordError` | `src/AmazonIncidentManager/Errors/DeleteIncidentRecordError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

