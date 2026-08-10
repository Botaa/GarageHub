import { useRegisterSW } from 'virtual:pwa-register/react'

export function PwaUpdatePrompt() {
  const {
    needRefresh: [needRefresh, setNeedRefresh],
    offlineReady: [offlineReady, setOfflineReady],
    updateServiceWorker,
  } = useRegisterSW()

  if (!needRefresh && !offlineReady) {
    return null
  }

  const close = () => {
    setNeedRefresh(false)
    setOfflineReady(false)
  }

  return (
    <aside className="pwa-toast" role="status" aria-live="polite">
      <p>
        {offlineReady
          ? 'A GarageHub mostantól offline is megnyitható.'
          : 'Elérhető a GarageHub új verziója.'}
      </p>
      <div className="pwa-toast__actions">
        {needRefresh && (
          <button type="button" onClick={() => updateServiceWorker(true)}>
            Frissítés
          </button>
        )}
        <button type="button" className="secondary" onClick={close}>
          Bezárás
        </button>
      </div>
    </aside>
  )
}
