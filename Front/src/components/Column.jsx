export default function Column({
  className,
  title,
  showRefresh = false,
  onRefresh,
  items,
  getKey,
  renderRight,
  kind, 
  selected,
  onToggle
}) {
  return (
    <div className={`col ${className || ""}`}>
      <div className="col-header">
        <span>{title}</span>
        {showRefresh }
      </div>
      <div className="col-body">
        {items.length === 0 && <div className="empty">Sin elementos</div>}
        {items.map((it) => {
          const key = getKey(it);
          const isSel = selected?.has ? selected.has(key) : false;
          return (
            <div
              key={key}
              className={`pill ${kind} ${isSel ? "selected" : ""}`}
              onClick={() => onToggle?.(key)}
              role="button"
            >
              <div className="dot" />
              <div style={{flex:1}}>
                <div style={{fontWeight:700}}>{it.id ? `OS ${it.id}` : it.title}</div>
                {it.subtitle && <div className="badge">{it.subtitle}</div>}
              </div>
              {renderRight ? renderRight(it) : null}
            </div>
          );
        })}
      </div>
    </div>
  );
}
