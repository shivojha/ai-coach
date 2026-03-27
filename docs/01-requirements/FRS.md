# Functional Requirements Specification (FRS)
**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27
**Status:** Draft

---

## 1. User Management

| ID | Requirement |
|---|---|
| FR-USR-01 | User can register with email and password |
| FR-USR-02 | User can log in and receive a JWT token |
| FR-USR-03 | User can update their profile (name, target role, target company) |
| FR-USR-04 | User can only access their own sessions and data |

## 2. Session Ingestion

| ID | Requirement |
|---|---|
| FR-ING-01 | User can upload an audio file (MP3, WAV, M4A, MP4) up to 500MB |
| FR-ING-02 | User can submit a plain text transcript directly (no audio) |
| FR-ING-03 | User can optionally tag a session with role, company, and interview type |
| FR-ING-04 | System returns a session ID immediately; processing is asynchronous |
| FR-ING-05 | System transcribes audio using Azure OpenAI Whisper |
| FR-ING-06 | System stores full transcript in the sessions table |
| FR-ING-07 | System chunks transcript by speaker turn / paragraph with overlap |
| FR-ING-08 | System embeds each chunk using text-embedding-ada-002 and stores in pgvector |
| FR-ING-09 | System updates session status through: pending → transcribing → embedding → ready → failed |
| FR-ING-10 | User can poll session status via GET /sessions/{id}/status |

## 3. Coaching Feedback

| ID | Requirement |
|---|---|
| FR-COA-01 | User can request coaching analysis on any session with status = ready |
| FR-COA-02 | System retrieves top-K semantically similar chunks from user's past sessions (personal memory RAG) |
| FR-COA-03 | System retrieves relevant coaching knowledge from shared knowledge base (knowledge RAG) |
| FR-COA-04 | System sends augmented prompt to GPT-4o and returns structured feedback |
| FR-COA-05 | Feedback includes: communication score, confidence score, content quality score (each 1–10) |
| FR-COA-06 | Feedback includes: list of filler words detected with frequency |
| FR-COA-07 | Feedback includes: STAR method adherence assessment |
| FR-COA-08 | Feedback includes: 2–3 concrete, prioritized improvement suggestions |
| FR-COA-09 | Feedback includes: comparison to user's previous sessions ("improved X, still struggling with Y") |
| FR-COA-10 | Coaching results are stored and associated with the session |

## 4. Session History & Progress

| ID | Requirement |
|---|---|
| FR-HIS-01 | User can view list of all their sessions with status, date, role, and scores |
| FR-HIS-02 | User can view full transcript and feedback for any past session |
| FR-HIS-03 | User can view a progress dashboard showing score trends over time |
| FR-HIS-04 | User can delete a session (cascades to chunks and feedback) |

## 5. Knowledge Base (Shared)

| ID | Requirement |
|---|---|
| FR-KB-01 | Admin can upload coaching documents (interview frameworks, role guides) |
| FR-KB-02 | Documents are chunked, embedded, and stored in pgvector (separate from user data) |
| FR-KB-03 | Knowledge base is shared across all users |

## 6. Usage & Limits

| ID | Requirement |
|---|---|
| FR-USG-01 | System tracks token usage and audio minutes per user per month |
| FR-USG-02 | System enforces soft cap: warns user at 80% of monthly limit |
| FR-USG-03 | System enforces hard cap: blocks new sessions at 100% of monthly limit |

---

## User Stories

```
As a job seeker,
  I want to upload my mock interview recording,
  So that I can receive objective feedback on my performance.

As a job seeker,
  I want to record and upload my real time interview recording,
  So that I can receive objective feedback on my performance.

As a job seeker,
  I want to practice some common questions or series of related question on a topic and record my mock interview recording,
  So that I can receive objective feedback on my performance and exam score if possibel or do it in phase 2.

As a job seeker,
  I want to see how my scores compare to my previous sessions,
  So that I can track whether I am improving.

As a job seeker,
  I want to know my most frequent filler words,
  So that I can consciously reduce them in future interviews.

As a user,
  I want my data to be private and isolated from other users,
  So that my interview content is not visible to others.
```
