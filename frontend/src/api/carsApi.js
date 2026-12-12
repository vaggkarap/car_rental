import { useEffect, useState } from 'react'

const API_URL = import.meta.env.VITE_API_URL

export async function fetchCars(){
    let res
    try {
        res = await fetch(`${API_URL}/api/cars`)
    } catch {
        throw new Error('Δεν ήταν δυνατή η σύνδεση με τον διακομιστή.')
    }
    if (!res.ok) throw new Error('Δεν ήταν δυνατή η φόρτωση των αυτοκινήτων.')

    return res.json()
}

export function useCars() {
    const [cars, setCars] = useState([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState('')

    useEffect(() => {
        let cancelled = false
        fetchCars()
            .then(data => {if (!cancelled) setCars(data)})
            .catch(e => {if (!cancelled) setError(e.message)})
            .finally(() => {if(!cancelled) setLoading(false)})
        return () => {cancelled = true}
    }, [])

    return {cars, loading, error}
}