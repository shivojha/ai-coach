# API Design
**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27

---

## Base URL
`https://api.aicoach.dev/api/v1`

## Authentication
All endpoints except `/auth/*` require:
```
Authorization: Bearer <jwt_token>
```

---

## Endpoints

### Auth
| Method | Path | Description |
|---|---|---|
| POST | `/auth/register` | Register new user |
| POST | `/auth/login` | Login, returns JWT |
| POST | `/auth/refresh` | Refresh JWT token |

### Users
| Method | Path | Description |
|---|---|---|
| GET | `/users/me` | Get current user profile |
| PUT | `/users/me` | Update profile (name, target role, company) |

### Sessions
| Method | Path | Description |
|---|---|---|
| POST | `/sessions` | Upload audio or submit transcript — returns 202 + sessionId |
| GET | `/sessions` | List user's sessions (paginated) |
| GET | `/sessions/{id}` | Get session details + transcript |
| GET | `/sessions/{id}/status` | Poll ingestion status |
| DELETE | `/sessions/{id}` | Delete session + chunks + feedback |

### Coaching
| Method | Path | Description |
|---|---|---|
| POST | `/sessions/{id}/coaching` | Request coaching analysis |
| GET | `/sessions/{id}/coaching` | Get coaching feedback for session |

### Progress
| Method | Path | Description |
|---|---|---|
| GET | `/users/me/progress` | Score trends over time |
| GET | `/users/me/usage` | Current month token/audio usage |

---

## Key Request/Response Shapes

### POST /sessions
```json
// multipart/form-data OR application/json
{
  "role": "Staff Software Engineer",
  "company": "Microsoft",
  "interviewType": "behavioral",
  "transcript": "optional plain text if no audio"
}
// + audio file as form field (optional)

// Response 202
{
  "sessionId": "uuid",
  "status": "pending"
}
```

### GET /sessions/{id}/coaching
```json
{
  "sessionId": "uuid",
  "scores": {
    "communication": 7,
    "confidence": 6,
    "content": 8
  },
  "fillerWords": {
    "um": 12,
    "like": 8,
    "you know": 3
  },
  "starAssessment": "Strong situation and task setup. Action steps lacked specificity. Result quantified well.",
  "suggestions": [
    "Reduce 'um' pauses — practice deliberate 2-second silence instead",
    "Add specific metrics to your action steps (team size, timelines, impact)",
    "Open answers with the result first (inverted pyramid)"
  ],
  "comparisonToPrevious": "Communication score improved +1.5 vs last session. Filler word count reduced by 30%. Still struggling with answer structure."
}
```

---

## Error Format
```json
{
  "error": {
    "code": "SESSION_NOT_READY",
    "message": "Session is still being processed. Current status: transcribing",
    "traceId": "abc123"
  }
}
```

## Status Codes
| Code | Meaning |
|---|---|
| 200 | Success |
| 202 | Accepted (async job started) |
| 400 | Bad request / validation error |
| 401 | Unauthenticated |
| 403 | Forbidden (not your resource) |
| 404 | Not found |
| 409 | Conflict (e.g. coaching already requested) |
| 429 | Rate limited |
| 500 | Internal server error |
