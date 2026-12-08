<!-- Generated file — do not edit; regenerated with the SDK. -->

# Getincidentrecord — operations

Accessor: `client.Getincidentrecord` · Source: `src/AmazonIncidentManager/Api/Getincidentrecord.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetIncidentRecord

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetIncidentRecord(GetIncidentRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `arn` ← `Arn`
- **Returns**: `GetIncidentRecordOutput`
- **Error**: `ApiException<GetIncidentRecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIncidentRecordRequest` | `src/AmazonIncidentManager/Requests/Getincidentrecord/GetIncidentRecordRequest.cs` |
| `GetIncidentRecordOutput` | `src/AmazonIncidentManager/Models/GetIncidentRecordOutput.cs` |
| `GetIncidentRecordError` | `src/AmazonIncidentManager/Errors/GetIncidentRecordError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIncidentManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

