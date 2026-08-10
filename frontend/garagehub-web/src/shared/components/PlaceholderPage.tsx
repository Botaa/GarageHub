type PlaceholderPageProps = {
  title: string
}

export function PlaceholderPage({ title }: PlaceholderPageProps) {
  return (
    <>
      <h1>{title}</h1>
      <section className="card">A modul fejlesztésre előkészítve.</section>
    </>
  )
}
