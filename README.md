# In_Process

## Git 관리 규칙

### 1. Git Commit 규칙

의미 있는 변경 사항을 하나의 작업 단위로 묶어 커밋합니다.

커밋 메시지는 `타입: 작업 내용` 형식으로 작성합니다.

| 타입 | 사용 목적 | 예시 |
| --- | --- | --- |
| `Feat` | 새로운 기능 추가 | `Feat: 플레이어 이동 기능 구현` |
| `Fix` | 버그 수정 | `Fix: 아이템 중복 생성 오류 수정` |
| `Refactor` | 기능 변경 없이 코드 개선 | `Refactor: 상호작용 코드 정리` |
| `Docs` | 문서 작성 및 수정 | `Docs: README 파일 작성` |
| `Chore` | 맵 수정 및 에셋 관련 작업 | `Chore: 공장 맵 수정` |

### 2. Branch 규칙

| Branch | 사용 목적 |
| --- | --- |
| `main` | 최종 완성된 버전 관리 |
| `develop` | 개발 완료된 기능 통합 |
| `feature/*` | 개별 기능 개발 |

- `main`에서는 직접 개발 작업을 진행하지 않습니다.
- `develop`에는 가급적 직접 커밋하지 않습니다.
- 새로운 기능은 `develop`에서 분기한 `feature/*` 브랜치에서 개발합니다.
- 하나의 `feature/*` 브랜치에서는 하나의 기능을 개발합니다.
- 기능을 완성하고 실행 및 기능 테스트를 진행한 뒤 `develop`에 병합합니다.

브랜치 이름 예시: `feature/player-movement`, `feature/inventory`
