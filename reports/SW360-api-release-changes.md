# SW360 API Release Changes

## Release Transition

- Repository: `eclipse-sw360/sw360`
- Old release: `sw360-20.1.0`
- New release: `sw360-20.1.1`
- Old release publication date: 2026-07-29
- New release publication date: 2026-08-24
- Generated: 2026-12-04T07:57:12.378Z

## Summary

- Added APIs: 3
- Removed APIs: 0
- Modified APIs: 32
- Breaking changes: 1

## API Changes

| API | Change | Modification | Severity | Breaking | Description |
| --- | --- | --- | --- | --- | --- |
| PUT:/projects/{id}/attachmentUsage | Added | - | Low | false | Operation exists only in the newer release. |
| POST:/vulnerabilities | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| GET:/releases | Modified | Parameter | Low | false | Added the `searchText` query parameter. |
| POST:/releases | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| POST:/releases/{releaseId}/attachments | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| GET:/projects | Modified | Parameter | Low | false | Added the `searchText` query parameter. |
| POST:/projects/{projectId}/attachments | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| POST:/projects/{id}/linkProjects | Modified | StatusCode | Low | false | Added the 409 response status. |
| GET:/packages | Modified | Parameter | Low | false | Added the `searchText` query parameter. |
| POST:/packages | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| GET:/components | Modified | Parameter | Low | false | Added the `searchText` query parameter. |
| POST:/components/{componentId}/attachments | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| PATCH:/vulnerabilities/{externalId} | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| PATCH:/vendors/{id} | Modified | StatusCode | Low | false | Added a response status. |
| PATCH:/releases/{id} | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| PATCH:/releases/{id}/attachment/{attachmentId} | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| PATCH:/releases/mergereleases | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| PATCH:/projects/{id} | Modified | StatusCode | Low | false | Added a response status. |
| PATCH:/projects/{id}/updateObligation | Modified | Parameter | Low | false | Added or changed obligation request parameters. |
| PATCH:/projects/{id}/attachment/{attachmentId} | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| PATCH:/projects/network/{id} | Modified | StatusCode+ResponseSchema | Low | false | Added a response status and changed the response schema. |
| PATCH:/packages/{id} | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| PATCH:/components/{id} | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| PATCH:/components/{id}/attachment/{attachmentId} | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| PATCH:/components/splitComponents | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| PATCH:/components/mergecomponents | Modified | Enum | Medium | false | Added `ADS_JSON` to attachment type enums. |
| GET:/reports | Modified | Parameter | Low | false | Added or changed report parameters. |
| GET:/reports/download | Modified | Parameter | Low | false | Added or changed report download parameters. |
| GET:/releases/{id}/fossology | Added | - | Low | false | Operation exists only in the newer release. |
| GET:/releases/{id}/adsInformation | Added | - | Low | false | Operation exists only in the newer release. |
| GET:/projects/{id}/releases/ecc | Modified | Parameter | High | true | Removed required `pageable` and added optional `searchText`. |
| GET:/moderationrequest | Modified | Parameter | Low | false | Added or changed moderation request parameters. |
| GET:/ecc | Modified | Parameter | Low | false | Added or changed ECC parameters. |
| GET:/components/{id}/releases | Modified | Parameter | Low | false | Added or changed component release parameters. |
| GET:/clearingrequests | Modified | Parameter | Low | false | Added or changed clearing request parameters. |

## Confidence

Comparison confidence: `High`

The comparison is runtime specification versus runtime specification:

- Old specification: exact `ghcr.io/eclipse-sw360/sw360:sw360-20.1.0` runtime image
- Latest specification: live `https://sw360.siemens.com/resource/v3/api-docs`

## Provenance

- Old runtime image: `ghcr.io/eclipse-sw360/sw360:sw360-20.1.0`
- Old runtime `info.version`: `20.1.0`
- Old API operations: 208 paths-based operations observed
- Latest live endpoint: `https://sw360.siemens.com/resource/v3/api-docs`
- Latest runtime `info.version`: `20.1.393`

## Metadata

The live `info.version` value `20.1.393` is metadata only and does not replace the exact release tag `sw360-20.1.1`.

## Warnings

- `sw360-20.2.0-rc-1` was ignored as a prerelease.
- Temporary specifications were kept outside the workspace and removed after report generation.
- Local `$ref` values were resolved for schema comparison, with circular references guarded.
