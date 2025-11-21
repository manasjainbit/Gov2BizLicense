# Multi-Tenant License Management System

A fully automated, enterprise-grade microservices-based license management system designed for government agencies.

## Project Overview

Complete license management system with:
- Multi-tenant architecture with complete data isolation
- CQRS pattern for optimized read/write operations
- Event-driven communication between microservices
- Automated background jobs for renewals
- Role-based access control
- Payment processing with Stripe
- Document management with AWS S3
- Email/SMS notifications

## Quick Start

```bash
cd deployment
docker-compose up -d
```

Access: http://localhost:5001
Login: admin@demo.com / Admin@123

## Architecture

Microservices: License, Payment, Document, Notification Services
API Gateway: Ocelot
Database: SQL Server (multi-tenant)
Message Queue: RabbitMQ
Background Jobs: Hangfire

See full documentation in project files.
