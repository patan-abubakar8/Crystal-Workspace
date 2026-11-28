import { createRouter, createRoute } from '@tanstack/react-router'
import { routeTree } from './routeTree.gen'

export const router = createRouter({
  routeTree,
})

// Register the root route type for type-safe route definitions
declare module '@tanstack/react-router' {
  interface Register {
    router: typeof router
  }
}