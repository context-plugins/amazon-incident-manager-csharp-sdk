<!-- Generated file — do not edit; regenerated with the SDK. -->

# Getreplicationset — operations

Accessor: `client.Getreplicationset` · Source: `src/AmazonIncidentManager/Api/Getreplicationset.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetReplicationSet

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetReplicationSet(GetReplicationSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `arn` ← `Arn`
- **Returns**: `GetReplicationSetOutput`
- **Error**: `ApiException<GetReplicationSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReplicationSetRequest` | `src/AmazonIncidentManager/Requests/Getreplicationset/GetReplicationSetRequest.cs` |
| `GetReplicationSetOutput` | `src/AmazonIncidentManager/Models/GetReplicationSetOutput.cs` |
| `GetReplicationSetError` | `src/AmazonIncidentManager/Errors/GetReplicationSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIncidentManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

