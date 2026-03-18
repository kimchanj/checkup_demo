import { useState } from 'react'

// 더미 데이터 — 나중에 API 호출로 교체될 자리
const DUMMY_DATA = [
  { no:1, rsvNo:'RSV20240001', patNm:'김민준', birth:'1985-03-12', typNm:'일반검진', rsvDt:'2024-03-18', rsvTm:'09:00', status:'접수완료', doctor:'이준호', remark:'' },
  { no:2, rsvNo:'RSV20240002', patNm:'박서연', birth:'1990-07-25', typNm:'종합검진', rsvDt:'2024-03-18', rsvTm:'09:30', status:'대기중',   doctor:'김태영', remark:'상복부 초음파 추가' },
  { no:3, rsvNo:'RSV20240003', patNm:'이도현', birth:'1978-11-03', typNm:'특수검진', rsvDt:'2024-03-18', rsvTm:'10:00', status:'접수완료', doctor:'이준호', remark:'' },
  { no:4, rsvNo:'RSV20240004', patNm:'최유나', birth:'2000-01-15', typNm:'일반검진', rsvDt:'2024-03-18', rsvTm:'10:30', status:'취소',     doctor:'박민서', remark:'고객 요청 취소' },
  { no:5, rsvNo:'RSV20240005', patNm:'정하윤', birth:'1965-09-30', typNm:'종합검진', rsvDt:'2024-03-18', rsvTm:'11:00', status:'대기중',   doctor:'김태영', remark:'' },
]

// 상태별 색상 — WinForms ApplyRowColors()와 동일한 역할
function getStatusStyle(status) {
  if (status === '접수완료') return { background: '#e8f5e9', color: '#2e7d32' }
  if (status === '대기중')   return { background: '#fff9db', color: '#856404' }
  if (status === '취소')     return { background: '#ffebee', color: '#c62828' }
  return {}
}

export default function ReservationPage() {
  // 검색조건 state — WinForms의 txtName.Text, dtpFrom.Value 와 동일한 역할
  const [cond, setCond] = useState({
    patNm:   '',
    dateFrom: '2024-03-01',
    dateTo:   '2024-03-31',
    typNm:   '전체',
  })

  // 조회 결과 state — WinForms의 DataTable 역할
  const [list, setList]         = useState([])

  // 선택된 행 state — WinForms의 dgvList.SelectedRows[0] 역할
  const [selected, setSelected] = useState(null)

  // 조회버튼 클릭 — WinForms BtnSearch_Click 역할
  function handleSearch() {
    // 나중에 여기가 fetch('/api/reservation?...') 로 바뀜
    let result = DUMMY_DATA
    if (cond.patNm)         result = result.filter(r => r.patNm.includes(cond.patNm))
    if (cond.typNm !== '전체') result = result.filter(r => r.typNm === cond.typNm)
    setList(result)
    setSelected(null)
  }

  // 초기화 버튼
  function handleClear() {
    setCond({ patNm:'', dateFrom:'2024-03-01', dateTo:'2024-03-31', typNm:'전체' })
    setList([])
    setSelected(null)
  }

  return (
    <div>
      {/* ── 검색영역 ── */}
      <div style={s.searchBox}>
        <SearchField label="수진자명">
          <input
            style={s.input}
            value={cond.patNm}
            onChange={e => setCond({ ...cond, patNm: e.target.value })}
          />
        </SearchField>

        <SearchField label="예약일자">
          <input type="date" style={s.input} value={cond.dateFrom}
            onChange={e => setCond({ ...cond, dateFrom: e.target.value })} />
          <span style={{ margin:'0 4px' }}>~</span>
          <input type="date" style={s.input} value={cond.dateTo}
            onChange={e => setCond({ ...cond, dateTo: e.target.value })} />
        </SearchField>

        <SearchField label="검진구분">
          <select style={s.input} value={cond.typNm}
            onChange={e => setCond({ ...cond, typNm: e.target.value })}>
            {['전체','일반검진','종합검진','특수검진'].map(t => (
              <option key={t}>{t}</option>
            ))}
          </select>
        </SearchField>

        <button style={s.btnPrimary} onClick={handleSearch}>조회</button>
        <button style={s.btnDefault} onClick={handleClear}>초기화</button>
      </div>

      {/* ── 그리드 ── */}
      <div style={s.tableWrap}>
        <table style={s.table}>
          <thead>
            <tr style={s.thead}>
              {['NO','예약번호','수진자명','생년월일','검진구분','예약일자','예약시간','접수상태','담당의','비고'].map(h => (
                <th key={h} style={s.th}>{h}</th>
              ))}
            </tr>
          </thead>
          <tbody>
            {list.length === 0 ? (
              <tr><td colSpan={10} style={s.noData}>조회 버튼을 클릭하세요.</td></tr>
            ) : (
              list.map(row => (
                <tr
                  key={row.no}
                  style={{
                    ...s.tr,
                    ...(selected?.no === row.no ? s.trSelected : {}),
                    cursor: 'pointer',
                  }}
                  onClick={() => setSelected(row)}
                >
                  <td style={s.td}>{row.no}</td>
                  <td style={s.td}>{row.rsvNo}</td>
                  <td style={s.td}>{row.patNm}</td>
                  <td style={s.td}>{row.birth}</td>
                  <td style={s.td}>{row.typNm}</td>
                  <td style={s.td}>{row.rsvDt}</td>
                  <td style={s.td}>{row.rsvTm}</td>
                  <td style={s.td}>
                    <span style={{ ...s.badge, ...getStatusStyle(row.status) }}>
                      {row.status}
                    </span>
                  </td>
                  <td style={s.td}>{row.doctor}</td>
                  <td style={{ ...s.td, textAlign:'left' }}>{row.remark}</td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      {/* ── 하단 상세 ── */}
      <div style={s.detailBox}>
        <div style={s.detailTitle}>▶ 상세 정보</div>
        <div style={s.detailFields}>
          <DetailField label="예약번호" value={selected?.rsvNo} />
          <DetailField label="수진자명" value={selected?.patNm} />
          <DetailField label="검진구분" value={selected?.typNm} />
          <DetailField label="예약일시" value={selected ? `${selected.rsvDt} ${selected.rsvTm}` : ''} />
          <DetailField label="담당의"   value={selected?.doctor} />
          <DetailField label="비고"     value={selected?.remark} />
        </div>
      </div>
    </div>
  )
}

// ── 재사용 소컴포넌트들 ──────────────────────────────

// 검색 필드 래퍼 — label + children 묶음
function SearchField({ label, children }) {
  return (
    <div style={{ display:'flex', alignItems:'center', gap:'4px' }}>
      <span style={{ fontSize:'12px', color:'#555', whiteSpace:'nowrap' }}>{label}</span>
      {children}
    </div>
  )
}

// 상세 필드 — label + 읽기전용 input
function DetailField({ label, value }) {
  return (
    <div style={{ display:'flex', alignItems:'center', gap:'6px' }}>
      <span style={{ fontSize:'12px', color:'#777', whiteSpace:'nowrap', width:'52px', textAlign:'right' }}>{label}</span>
      <input
        readOnly
        value={value || ''}
        style={{ ...s.input, background:'#f5f7fa', width:'150px' }}
      />
    </div>
  )
}

// ── 스타일 ──────────────────────────────────────────
const s = {
  searchBox:   { display:'flex', flexWrap:'wrap', gap:'12px', alignItems:'center', background:'#f5f7fa', padding:'12px 16px', borderRadius:'6px', marginBottom:'12px' },
  input:       { height:'28px', padding:'0 8px', border:'1px solid #ccc', borderRadius:'4px', fontSize:'12px', outline:'none' },
  btnPrimary:  { height:'28px', padding:'0 16px', background:'#1a3c6e', color:'#fff', border:'none', borderRadius:'4px', cursor:'pointer', fontSize:'12px' },
  btnDefault:  { height:'28px', padding:'0 16px', background:'#fff', color:'#333', border:'1px solid #ccc', borderRadius:'4px', cursor:'pointer', fontSize:'12px' },
  tableWrap:   { border:'1px solid #e0e0e0', borderRadius:'6px', overflow:'hidden', marginBottom:'12px' },
  table:       { width:'100%', borderCollapse:'collapse', fontSize:'12px' },
  thead:       { background:'#f0f4f8' },
  th:          { padding:'8px 6px', textAlign:'center', borderBottom:'1px solid #ddd', fontWeight:'bold', whiteSpace:'nowrap' },
  tr:          { borderBottom:'1px solid #f0f0f0' },
  trSelected:  { outline:'2px solid #1a3c6e', outlineOffset:'-2px', background:'#e8f0fe' },
  td:          { padding:'7px 6px', textAlign:'center', whiteSpace:'nowrap' },
  noData:      { padding:'40px', textAlign:'center', color:'#aaa' },
  badge:       { display:'inline-block', padding:'2px 8px', borderRadius:'10px', fontSize:'11px', fontWeight:'bold' },
  detailBox:   { border:'1px solid #e0e0e0', borderRadius:'6px', padding:'12px 16px', background:'#fafafa' },
  detailTitle: { fontSize:'13px', fontWeight:'bold', marginBottom:'10px', color:'#1a3c6e' },
  detailFields:{ display:'flex', flexWrap:'wrap', gap:'12px' },
}