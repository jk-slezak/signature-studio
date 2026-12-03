import { screen, waitFor, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import axe from 'axe-core'
import { http } from 'msw/http'
import { describe, expect, it } from 'vitest'
import { App } from './App.tsx'
import type { Template, User } from './api/types.ts'
import { templates, users } from './test/fixtures.ts'
import { problemResponse, server } from './test/server.ts'
import { renderWithClient } from './test/renderWithClient.tsx'

const [ada, ben, chloe] = users
const [classic, compact] = templates

const previewElement = () => document.querySelector('signature-preview')

async function renderLoadedApp() {
  renderWithClient(<App />)
  await screen.findByRole('group', { name: 'Choose a person' })
  await screen.findByRole('group', { name: 'Choose a template' })
}

function expectPreviewOf(user: User, template: Template) {
  const element = previewElement()
  expect(element).toHaveAttribute('template-id', template.id)
  expect(element).toHaveAttribute('display-name', user.displayName)
}

describe('App', () => {
  it('previews the first person with the first template once the directory loads', async () => {
    await renderLoadedApp()

    expect(screen.getByRole('heading', { level: 1, name: 'Signature Studio' })).toBeInTheDocument()
    expect(screen.getByRole('radio', { name: /Ada Nowak/ })).toBeChecked()
    expect(screen.getByRole('radio', { name: /Classic/ })).toBeChecked()
    expectPreviewOf(ada, classic)
    expect(previewElement()).toHaveAttribute('photo-url', ada.photoUrl)
    expect(screen.getByText('Loading the preview engine…')).toHaveAttribute('role', 'status')
  })

  it('leaves out the attributes of missing directory fields', async () => {
    await renderLoadedApp()

    await userEvent.click(screen.getByRole('radio', { name: /Chloé Dubois/ }))

    expectPreviewOf(chloe, classic)
    expect(previewElement()).not.toHaveAttribute('job-title')
    expect(previewElement()).not.toHaveAttribute('mail')
  })

  it('enables copying once the API has rendered the signature', async () => {
    await renderLoadedApp()

    await waitFor(() => expect(screen.getByRole('button', { name: 'Copy HTML' })).toBeEnabled())
  })

  it('shows a render failure in place of the copy buttons', async () => {
    server.use(
      http.post('/api/signatures/render', () => problemResponse({ status: 500, title: 'Rendering failed' }), {
        once: true,
      }),
    )
    await renderLoadedApp()

    const alert = await screen.findByRole('alert')
    expect(alert).toHaveTextContent('Rendering failed')
    expect(screen.queryByRole('button', { name: 'Copy HTML' })).not.toBeInTheDocument()

    await userEvent.click(within(alert).getByRole('button', { name: 'Try again' }))

    expect(await screen.findByRole('button', { name: 'Copy HTML' })).toBeEnabled()
  })

  it('lets a keyboard user pick another person', async () => {
    const user = userEvent.setup()
    await renderLoadedApp()

    await user.tab()
    expect(screen.getByRole('link', { name: 'Skip to main content' })).toHaveFocus()
    await user.tab()
    expect(screen.getByRole('radio', { name: /Ada Nowak/ })).toHaveFocus()
    await user.keyboard('{ArrowDown}')

    expect(screen.getByRole('radio', { name: /Ben Carter/ })).toBeChecked()
    expectPreviewOf(ben, classic)
  })

  it('updates the preview when another template is chosen', async () => {
    await renderLoadedApp()

    await userEvent.click(screen.getByRole('radio', { name: /Compact/ }))

    expectPreviewOf(ada, compact)
  })

  it('shows the API problem detail and recovers on retry', async () => {
    server.use(
      http.get(
        '/api/users',
        () => problemResponse({ status: 503, title: 'Service Unavailable', detail: 'The directory is offline.' }),
        { once: true },
      ),
    )
    renderWithClient(<App />)

    const alert = await screen.findByRole('alert')
    expect(alert).toHaveTextContent('The directory is offline.')

    await userEvent.click(within(alert).getByRole('button', { name: 'Try again' }))

    expect(await screen.findByRole('radio', { name: /Ada Nowak/ })).toBeChecked()
  })

  it('has no detectable accessibility violations', async () => {
    await renderLoadedApp()

    const results = await axe.run(document.body, {
      iframes: false,
      rules: { 'color-contrast': { enabled: false } },
    })

    expect(results.violations.map(({ id, help }) => `${id}: ${help}`)).toEqual([])
  })
})

