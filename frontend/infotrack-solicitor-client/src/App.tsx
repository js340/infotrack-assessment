import { useState } from 'react'
import './App.css'

const defaultLocations = [
  'London',
  'Birmingham',
  'Leeds',
  'Manchester',
  'Sheffield',
  'Bradford',
  'Liverpool',
  'Bristol',
]

type SolicitorListing = {
  firmName: string
  phoneNumber?: string | null
  address: string
  websiteUrl?: string | null
  profileUrl?: string | null
}

type LocationSearchResult = {
  location: string
  listings: SolicitorListing[]
}

type SolicitorSearchResponse = {
  resultsByLocation: LocationSearchResult[]
}

type TableRow = SolicitorListing & {
  location: string
}

function App() {
  const [rows, setRows] = useState<TableRow[]>([])
  const [selectedLocations, setSelectedLocations] = useState(defaultLocations)
  const [newLocation, setNewLocation] = useState('')
  const [isLoading, setIsLoading] = useState(false)
  const [error, setError] = useState('')
  const [hideBlankPhones, setHideBlankPhones] = useState(false)
  const [hideBlankWebsites, setHideBlankWebsites] = useState(false)
  const [locationSortDirection, setLocationSortDirection] = useState<
    'asc' | 'desc'
  >('asc')

  const displayedRows = rows
    .filter((row) => !hideBlankPhones || row.phoneNumber?.trim())
    .filter((row) => !hideBlankWebsites || row.websiteUrl?.trim())
    .sort((first, second) => {
      const result = first.location.localeCompare(second.location)
      return locationSortDirection === 'asc' ? result : -result
    })

  function addLocation() {
    const trimmedLocation = newLocation.trim()

    if (!trimmedLocation) {
      return
    }

    setSelectedLocations((locations) => [...locations, trimmedLocation])
    setNewLocation('')
  }

  async function searchSolicitors() {
    setIsLoading(true)
    setError('')
    setRows([])

    try {
      const response = await fetch('/api/solicitors/search', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ locations: selectedLocations }),
      })

      if (!response.ok) {
        throw new Error('Search request failed')
      }

      const data = (await response.json()) as SolicitorSearchResponse
      const nextRows = data.resultsByLocation.flatMap((result) =>
        result.listings.map((listing) => ({
          ...listing,
          location: result.location,
        })),
      )

      setRows(nextRows)
    } catch {
      setError('Could not load solicitor results.')
    } finally {
      setIsLoading(false)
    }
  }

  return (
    <main className="page">
      <h1>InfoTrack Solicitor Finder</h1>

      <section className="location-selector">
        <h2>Locations</h2>

        <div className="selected-locations">
          {selectedLocations.map((location, index) => (
            <span className="location-pill" key={`${location}-${index}`}>
              {location}
              <button
                type="button"
                onClick={() =>
                  setSelectedLocations((locations) =>
                    locations.filter((_, itemIndex) => itemIndex !== index),
                  )
                }
              >
                Remove
              </button>
            </span>
          ))}
        </div>

        <div className="add-location">
          <input
            type="text"
            value={newLocation}
            onChange={(event) => setNewLocation(event.target.value)}
            placeholder="Add location"
          />
          <button type="button" onClick={addLocation}>
            Add
          </button>
        </div>

        {selectedLocations.length === 0 && <p>Add at least one location.</p>}
      </section>

      <button
        type="button"
        onClick={searchSolicitors}
        disabled={isLoading || selectedLocations.length === 0}
      >
        Search solicitors
      </button>

      {isLoading && <p>Loading solicitor results...</p>}
      {error && <p className="error">{error}</p>}

      {rows.length > 0 && (
        <table>
          <thead>
            <tr>
              <th>
                Location
                <button
                  type="button"
                  className="sort-button"
                  onClick={() =>
                    setLocationSortDirection((direction) =>
                      direction === 'asc' ? 'desc' : 'asc',
                    )
                  }
                >
                  {locationSortDirection === 'asc' ? '↑' : '↓'}
                </button>
              </th>
              <th>Firm name</th>
              <th>
                Phone number
                <label className="header-filter">
                  <input
                    type="checkbox"
                    checked={hideBlankPhones}
                    onChange={(event) =>
                      setHideBlankPhones(event.target.checked)
                    }
                  />
                  Hide blanks
                </label>
              </th>
              <th>Address</th>
              <th>
                Website
                <label className="header-filter">
                  <input
                    type="checkbox"
                    checked={hideBlankWebsites}
                    onChange={(event) =>
                      setHideBlankWebsites(event.target.checked)
                    }
                  />
                  Hide blanks
                </label>
              </th>
              <th>Profile</th>
            </tr>
          </thead>
          <tbody>
            {displayedRows.map((row, index) => (
              <tr key={`${row.location}-${row.firmName}-${index}`}>
                <td>{row.location}</td>
                <td>{row.firmName}</td>
                <td>{row.phoneNumber || '-'}</td>
                <td>{row.address || '-'}</td>
                <td>
                  {row.websiteUrl ? (
                    <a href={row.websiteUrl} target="_blank">
                      Website
                    </a>
                  ) : (
                    '-'
                  )}
                </td>
                <td>
                  {row.profileUrl ? (
                    <a href={row.profileUrl} target="_blank">
                      Profile
                    </a>
                  ) : (
                    '-'
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </main>
  )
}

export default App
