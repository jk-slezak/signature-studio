import type { Template, User } from '../api/types.ts'

export const users: User[] = [
  {
    id: 'ada-nowak',
    displayName: 'Ada Nowak',
    jobTitle: 'Frontend Developer',
    department: 'Engineering',
    mail: 'ada.nowak@example.com',
    phone: '+48 600 100 200',
    photoUrl: 'https://signatures.example.com/api/users/ada-nowak/photo',
  },
  {
    id: 'ben-carter',
    displayName: 'Ben Carter',
    jobTitle: 'Product Manager',
    department: null,
    mail: 'ben.carter@example.com',
    phone: null,
    photoUrl: 'https://signatures.example.com/api/users/ben-carter/photo',
  },
  {
    id: 'chloe-dubois',
    displayName: 'Chloé Dubois',
    jobTitle: null,
    department: 'Sales',
    mail: null,
    phone: null,
    photoUrl: 'https://signatures.example.com/api/users/chloe-dubois/photo',
  },
]

export const templates: Template[] = [
  { id: 'classic', name: 'Classic', description: 'Photo on the left, details on the right.' },
  { id: 'compact', name: 'Compact', description: 'One line of contact details, no photo.' },
]

export const renderedSignatureHtml = (user: User, template: Template) =>
  `<table role="presentation"><tr><td><strong>${user.displayName}</strong></td><td>${template.name}</td></tr></table>`
