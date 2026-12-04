# SW360 Compatibility Report

## Application

- Application: `continuous-clearing`
- Repository: `https://github.com/siemens/continuous-clearing.git`
- Branch: `feature/sw360_api_release_analysis`
- Release transition: `sw360-20.1.0` -> `sw360-20.1.1`
- Risk: `Medium`
- Comparison confidence: `High`

## Summary

- Used APIs: 19
- APIs with reported changes: 7
- Added APIs: 0
- Modified APIs: 7
- Removed APIs: 0
- Unchanged APIs: 12
- Unresolved APIs: 0
- Breaking APIs: 0
- Critical APIs: 0
- High APIs: 0
- Medium APIs: 3
- Low APIs: 4

## Changed or Unresolved APIs

| API | Status | Severity | Breaking | Details | Affected Files |
| --- | --- | --- | --- | --- | --- |
| `GET:/resource/api/projects` | Modified | Low | false | Runtime OpenAPI contract changed: Parameter. (Parameter) | `src/SIT.APICommunications/SW360Apicommunication.cs`<br>`src/SIT.APICommunications/ApiConstant.cs`<br>`src/SIT.APICommunications/Sw360PagedApiResponseFetcher.cs`<br>`pipelines/templates/build/azure-pipelines-resolve-sw360-project-id-step-template.yml`<br>`pipelines/templates/azure-pipelines-start-sw360-fossology-containers-template.yml` |
| `GET:/resource/api/components` | Modified | Low | false | Runtime OpenAPI contract changed: Parameter. (Parameter) | `src/SIT.APICommunications/SW360Apicommunication.cs`<br>`src/SIT.APICommunications/ApiConstant.cs`<br>`src/SIT.APICommunications/Sw360PagedApiResponseFetcher.cs` |
| `POST:/resource/api/releases` | Modified | Medium | false | Runtime OpenAPI contract changed: Enum. (Enum) | `src/SIT.APICommunications/SW360Apicommunication.cs`<br>`src/SIT.APICommunications/ApiConstant.cs` |
| `PATCH:/resource/api/releases/{id}` | Modified | Medium | false | Runtime OpenAPI contract changed: Enum. (Enum) | `src/SIT.APICommunications/SW360Apicommunication.cs`<br>`src/SIT.APICommunications/ApiConstant.cs` |
| `PATCH:/resource/api/components/{id}` | Modified | Medium | false | Runtime OpenAPI contract changed: Enum. (Enum) | `src/SIT.APICommunications/SW360Apicommunication.cs`<br>`src/SIT.APICommunications/ApiConstant.cs` |
| `PATCH:/resource/api/projects/{id}` | Modified | Low | false | Runtime OpenAPI contract changed: StatusCode. (StatusCode) | `src/SIT.APICommunications/SW360Apicommunication.cs`<br>`src/SIT.APICommunications/ApiConstant.cs` |
| `GET:/resource/api/releases` | Modified | Low | false | Runtime OpenAPI contract changed: Parameter. (Parameter) | `src/SIT.APICommunications/SW360Apicommunication.cs`<br>`src/SIT.APICommunications/ApiConstant.cs`<br>`src/SIT.Facade/SW360ApicommunicationFacade.cs`<br>`src/SIT.APICommunications/Sw360PagedApiResponseFetcher.cs`<br>`src/SIT.Services/Sw360Service.cs` |

## Provenance

```json
{
  "oldSpecification": {
    "source": "runtime-api-docs",
    "image": "ghcr.io/eclipse-sw360/sw360:sw360-20.1.0",
    "infoVersion": "20.1.0"
  },
  "latestSpecification": {
    "source": "runtime-api-docs-live",
    "endpoint": "https://sw360.siemens.com/resource/v3/api-docs",
    "infoVersion": "20.1.393"
  }
}
```
