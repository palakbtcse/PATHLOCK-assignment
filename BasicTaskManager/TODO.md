# TODO for Assignment 2: Full-Stack Project Management System

## Backend (.NET 8 with EF Core and SQLite)
- [ ] Add Entity Framework Core and SQLite packages to TaskManagerApi.csproj
- [ ] Create User model (Id, Username, Email, PasswordHash, CreatedAt)
- [ ] Create Project model (Id, Title, Description, CreatedAt, UserId - foreign key to User)
- [ ] Update Task model (Id, Title, DueDate, IsCompleted, ProjectId - foreign key to Project)
- [ ] Create DTOs: RegisterDto, LoginDto, ProjectDto, TaskDto
- [ ] Create AuthService for JWT generation/validation
- [ ] Create ProjectService for project CRUD
- [ ] Create TaskService for task CRUD
- [ ] Update Program.cs: Add DbContext, JWT authentication, new endpoints with auth middleware
- [ ] Implement endpoints: Auth (register/login), Projects (GET/POST/GET{id}/DELETE), Tasks (POST/PUT/DELETE per project)
- [ ] Add data seeding for initial user if needed
- [ ] Run EF migrations and update database

## Frontend (React + TypeScript)
- [ ] Install TypeScript, React Router, Axios dependencies
- [ ] Convert App.js to App.tsx with TypeScript
- [ ] Create AuthContext for JWT management
- [ ] Create pages: Login, Register, Dashboard, ProjectDetails
- [ ] Implement routing with React Router
- [ ] Add forms for registration/login with validation
- [ ] Implement Dashboard: list projects, create/delete projects
- [ ] Implement ProjectDetails: list tasks, add/update/delete tasks, toggle completion
- [ ] Add error handling and loading states
- [ ] Update API calls to include JWT in headers

## Testing and Integration
- [ ] Test backend endpoints with Postman or similar
- [ ] Test frontend-backend integration
- [ ] Verify authentication flow
- [ ] Verify CRUD operations for projects and tasks
- [ ] Ensure users can only access their own data
