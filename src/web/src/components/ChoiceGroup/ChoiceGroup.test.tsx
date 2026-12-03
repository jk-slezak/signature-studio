import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { ChoiceGroup } from './ChoiceGroup.tsx'

const colors = [
  { id: 'red', label: 'Red' },
  { id: 'green', label: 'Green' },
  { id: 'blue', label: 'Blue' },
]

function renderColors(selectedId: string | undefined, options = colors) {
  const onSelect = vi.fn()

  render(
    <ChoiceGroup
      legend="Pick a color"
      name="color"
      options={options}
      selectedId={selectedId}
      onSelect={onSelect}
      renderOption={(color) => <span>{color.label}</span>}
      emptyMessage="No colors yet."
    />,
  )

  return onSelect
}

describe('ChoiceGroup', () => {
  it('names the group with a heading legend and checks the selected option', () => {
    renderColors('green')

    const group = screen.getByRole('group', { name: 'Pick a color' })
    expect(group).toContainElement(screen.getByRole('heading', { level: 2, name: 'Pick a color' }))
    expect(screen.getByRole('radio', { name: 'Green' })).toBeChecked()
    expect(screen.getByRole('radio', { name: 'Red' })).not.toBeChecked()
  })

  it('selects an option on click', async () => {
    const onSelect = renderColors('red')

    await userEvent.click(screen.getByText('Blue'))

    expect(onSelect).toHaveBeenCalledWith('blue')
  })

  it('moves the selection with arrow keys', async () => {
    const user = userEvent.setup()
    const onSelect = renderColors('red')

    await user.tab()
    await user.keyboard('{ArrowDown}')

    expect(onSelect).toHaveBeenLastCalledWith('green')
  })

  it('explains when there is nothing to choose', () => {
    renderColors(undefined, [])

    expect(screen.queryByRole('radio')).not.toBeInTheDocument()
    expect(screen.getByText('No colors yet.')).toBeInTheDocument()
  })
})
