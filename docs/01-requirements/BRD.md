# Business Requirements Document (BRD)
**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27
**Status:** Draft

---

## 1. Business Objective

Build a personal AI-powered interview coaching platform that:
- Analyzes interview recordings or practice sessions
- Delivers contextual, personalized feedback
- Tracks improvement over time across sessions
- Showcases production-level AI architecture on Azure

## 2. Business Context

| Item | Detail |
|---|---|
| Owner | Personal / Portfolio Project |
| Target Users | Self + small group of friends (~10 users) |
| Primary Goal | Interview preparation and skill improvement |
| Secondary Goal | AI architect portfolio showcase |
| Timeline | MVP in 4–6 weeks |

## 3. Business Problems Solved

1. **Generic feedback problem** — Existing tools give template-based advice. This system gives feedback grounded in the user's own history and patterns.
2. **No longitudinal tracking** — Users cannot see improvement trends across sessions over time.
3. **Friction in practice** — No easy way to review your own interview performance objectively.

## 4. Personas

### Persona 1 — The Job Seeker (Primary)
- Actively interviewing for software engineering roles
- Practices mock interviews 2–3x per week
- Wants specific, actionable feedback on communication and answer quality
- Tracks progress over weeks of preparation

### Persona 2 — The Career Switcher
- Transitioning into a new domain (e.g., IC → management)
- Needs coaching on new interview formats (behavioral, case studies)
- Less experienced with structured interview frameworks (STAR, etc.)

### Persona 3 — The AI Architect (Portfolio Reviewer)
- Technical evaluator reviewing the project as a portfolio piece
- Assesses architectural decisions, Azure service choices, AI pipeline design
- Expects production-level thinking: observability, cost, scalability

## 5. Success Metrics

| Metric | Target |
|---|---|
| Time from upload to feedback | < 3 minutes |
| User satisfaction with feedback relevance | > 4/5 rating |
| Session-over-session improvement tracking | Available by session 3 |
| System uptime | > 99% (best effort, personal use) |
| Monthly infra cost | < $50/mo for 10 users |

## 6. Constraints

- **Budget:** ~$35–50/mo Azure spend maximum
- **Users:** ~10 concurrent users (friends + self)
- **Cloud:** Azure only
- **Stack:** .NET/C# backend, React frontend
- **AI Provider:** Azure OpenAI (GPT-4o, Whisper, ada-002)
- **No mobile app** in MVP scope

## 7. Out of Scope (MVP)

- Real-time live session coaching
- Video analysis (facial expressions, body language)
- Mobile app
- Multi-tenancy / enterprise features
- Payment / subscription billing
- Integration with job boards or LinkedIn
