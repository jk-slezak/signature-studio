import type { User } from '../../api/types.ts'
import { ChoiceGroup } from '../../components/ChoiceGroup/ChoiceGroup.tsx'
import styles from './UserPicker.module.less'

interface UserPickerProps {
  users: readonly User[]
  selectedId: string | undefined
  onSelect: (id: string) => void
}

const AVATAR_SIZE = 40

export function UserPicker({ users, selectedId, onSelect }: UserPickerProps) {
  return (
    <ChoiceGroup
      legend="Choose a person"
      name="user"
      options={users}
      selectedId={selectedId}
      onSelect={onSelect}
      renderOption={(user) => <UserOption user={user} />}
      emptyMessage="The directory has no people yet."
    />
  )
}

function UserOption({ user }: { user: User }) {
  const role = [user.jobTitle, user.department].filter(Boolean).join(' · ')

  return (
    <>
      <img
        className={styles.avatar}
        src={user.photoUrl}
        alt=""
        width={AVATAR_SIZE}
        height={AVATAR_SIZE}
        loading="lazy"
      />
      <span className={styles.text}>
        <span className={styles.name}>{user.displayName}</span>
        {role && <span className={styles.role}>{role}</span>}
      </span>
    </>
  )
}
