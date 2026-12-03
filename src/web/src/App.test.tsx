import { screen, waitFor, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import axe from 'axe-core'
import { http } from 'msw/http'
import { describe, expect, it } from 'vitest'
import { App } from './App.tsx'
import { renderedSignatureHtml, templates, users } from './test/fixtures.ts'
import { problemResponse, server } from './test/server.ts'
import { renderWithClient } from './test/renderWithClient.tsx'

const [ada, ben] = users
const [classic, compact] = templates

const previewSource = () => screen.getByTitle('Signature preview').getAttribute('srcdoc')

async function renderLoadedApp() {
  renderWithClient(<App />)
  await screen.findByRole('group', { name: 'Choose a person' })
  await screen.findByTitle('Signature preview')
}

async function expectPreviewOf(user: (typeof users)[number], template: (typeof templates)[number]) {
  await waitFor(() => expect(previewSource()).toContain(renderedSignatureHtml(user, template)))
}

describe('App', () => {
  it('previews the first person with the first template once the directory loads', async () => {
    await renderLoadedApp()

    expect(screen.getByRole('heading', { level: 1, name: 'Signature Studio' })).toBeInTheDocument()
    expect(screen.getByRole('radio', { name: /Ada Nowak/ })).toBeChecked()
    expect(screen.getByRole('radio', { name: /Classic/ })).toBeChecked()
    await expectPreviewOf(ada, classic)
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
    await expectPreviewOf(ben, classic)
  })

  it('updates the preview when another template is chosen', async () => {
    await renderLoadedApp()

    await userEvent.click(screen.getByRole('radio', { name: /Compact/ }))

    await expectPreviewOf(ada, compact)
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

