import { createContext } from 'react'

export const PageHeaderContext = createContext<{
  heading: HTMLDivElement | null
  tabs: HTMLDivElement | null
  actions: HTMLDivElement | null
}>({ heading: null, tabs: null, actions: null })
