export interface User {
  id: string
  displayName: string
  jobTitle: string | null
  department: string | null
  mail: string | null
  phone: string | null
  photoUrl: string
}

export interface Template {
  id: string
  name: string
  description: string
}

export interface RenderedSignature {
  html: string
}

export interface ProblemDetails {
  type?: string
  title?: string
  status?: number
  detail?: string
  errors?: Record<string, string[]>
}
