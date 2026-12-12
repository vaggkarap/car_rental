import { Link } from 'react-router-dom'
import { useCars } from '../api/carsApi'
import CarCard from '../components/CarCard'
import { useFavourites } from '../context/FavouritesContext'

export default function FavouritesPage() {
  const { ids, toggle } = useFavourites()
  const { cars, loading, error: loadError} = useCars()
  const favouriteCars = cars.filter(c => ids.includes(c.id))

  if (loading) {
    return (
      <section className="section cars-page">
        <h2>Αγαπημένα</h2>
        <p>Φόρτωση...</p>
      </section>
    )
  }

  if (loadError) {
    return (
      <section className="section cars-page">
        <h2>Αγαπημένα</h2>
        <p className="error" role="alert">{loadError}</p>
      </section>
    )
  }

  return (
    <section className="section cars-page">
      <h2>Αγαπημένα</h2>

      {favouriteCars.length === 0 ? (
        <p>Δεν έχεις αγαπημένα ακόμα. <Link to="/cars">Δες τα αυτοκίνητα</Link></p>
      ) : (
        <div className="car-grid">
          {favouriteCars.map(car => (
            <CarCard key={car.id} car={car} isFavourite onToggleFavourite={toggle} />
          ))}
        </div>
      )}
    </section>
  )
}