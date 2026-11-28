import { Route as rootRoute } from './routes/__root__'
import { Route as indexRoute } from './routes/index'
import { Route as loginRoute } from './routes/login'
import { Route as dashboardRoute } from './routes/dashboard'
import { Route as employeesRoute } from './routes/employees'
import { Route as departmentsRoute } from './routes/departments'
import { Route as leavesRoute } from './routes/leaves'
import { Route as attendanceRoute } from './routes/attendance'
import { Route as rolesRoute } from './routes/roles'
import { Route as projectsRoute } from './routes/projects'
import { Route as tasksRoute } from './routes/tasks'

export const routeTree = {
  ...rootRoute,
  children: [
    indexRoute,
    loginRoute,
    dashboardRoute,
    employeesRoute,
    departmentsRoute,
    leavesRoute,
    attendanceRoute,
    rolesRoute,
    projectsRoute,
    tasksRoute,
  ],
} as const