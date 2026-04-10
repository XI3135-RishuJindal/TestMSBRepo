# Medication Service Design

## Technical Approach
The Medication Service is designed as a simple API Gateway using .NET Core Web API. It focuses on handling POST requests for medication data submissions.

## Architecture Decisions
- Use of .NET Core for building the API.
- Single endpoint for simplicity in testing.

## Data Flow
- Incoming requests are processed through the API Gateway, validated, and appropriate responses are returned.