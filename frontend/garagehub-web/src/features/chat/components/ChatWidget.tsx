import { useEffect, useRef, useState, type FormEvent } from 'react'
import { useAuth } from '../../auth/useAuth'
import { useRealtime } from '../useRealtime'
import { Icon } from '../../../shared/components/Icon'

const statusLabels = {
  connecting: 'Kapcsolódás…',
  connected: 'Online',
  reconnecting: 'Újracsatlakozás…',
  disconnected: 'Offline',
}

export function ChatWidget() {
  const { session } = useAuth()
  const { messages, status, sendMessage } = useRealtime()
  const [open, setOpen] = useState(false)
  const [content, setContent] = useState('')
  const [sending, setSending] = useState(false)
  const [seenCount, setSeenCount] = useState(0)
  const initialized = useRef(false)
  const messagesEnd = useRef<HTMLDivElement>(null)

  useEffect(() => {
    if (!initialized.current && messages.length > 0) {
      initialized.current = true
      setSeenCount(messages.length)
    } else if (open) {
      setSeenCount(messages.length)
    }
  }, [messages.length, open])

  useEffect(() => {
    if (open) messagesEnd.current?.scrollIntoView({ behavior: 'smooth' })
  }, [messages, open])

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    const message = content.trim()
    if (!message || sending) return
    setSending(true)
    try {
      await sendMessage(message)
      setContent('')
    } finally {
      setSending(false)
    }
  }

  const unread = Math.max(0, messages.length - seenCount)

  return <div className={`chat-widget ${open ? 'is-open' : ''}`}>
    {open && <section className="chat-panel" aria-label="Műhely chat">
      <header className="chat-header">
        <div><strong>Műhely chat</strong><small><span className={`connection-dot ${status}`} />{statusLabels[status]}</small></div>
        <button type="button" aria-label="Chat bezárása" onClick={() => setOpen(false)}>×</button>
      </header>
      <div className="chat-messages" aria-live="polite">
        {messages.length === 0 && <p className="chat-empty">Még nincs üzenet. Írj elsőként a csapatnak!</p>}
        {messages.map((message) => {
          const own = message.senderUserId === session?.user.id
          return <article key={message.id} className={`chat-message ${own ? 'own' : ''}`}>
            {!own && <small>{message.senderName} · {message.senderRole}</small>}
            <p>{message.content}</p>
            <time dateTime={message.createdAt}>{new Intl.DateTimeFormat('hu-HU', { hour: '2-digit', minute: '2-digit' }).format(new Date(message.createdAt))}</time>
          </article>
        })}
        <div ref={messagesEnd} />
      </div>
      <form className="chat-compose" onSubmit={submit}>
        <textarea
          aria-label="Üzenet"
          placeholder="Írj üzenetet…"
          maxLength={1000}
          rows={2}
          value={content}
          onChange={(event) => setContent(event.target.value)}
          onKeyDown={(event) => {
            if (event.key === 'Enter' && !event.shiftKey) {
              event.preventDefault()
              event.currentTarget.form?.requestSubmit()
            }
          }}
        />
        <button className="button" disabled={sending || !content.trim()}>{sending ? '…' : 'Küldés'}</button>
      </form>
    </section>}
    <button type="button" className="chat-launcher" aria-label="Műhely chat megnyitása" onClick={() => {
      setOpen((current) => !current)
      setSeenCount(messages.length)
    }}>
      <span aria-hidden="true"><Icon name="chat" /></span>
      <span>Chat</span>
      {unread > 0 && <b>{unread > 99 ? '99+' : unread}</b>}
    </button>
  </div>
}
